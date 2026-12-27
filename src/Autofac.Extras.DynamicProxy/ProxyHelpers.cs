// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Globalization;
using System.Reflection;
using Autofac.Core;
using Autofac.Core.Resolving.Pipeline;
using Castle.DynamicProxy;

namespace Autofac.Extras.DynamicProxy;

/// <summary>
/// Proxy creation and interceptor lookup shared by component and decorator registrations.
/// </summary>
internal static class ProxyHelpers
{
    /// <summary>
    /// The metadata key for interceptor services added with <c>InterceptedBy</c>.
    /// </summary>
    internal const string InterceptorsPropertyName = "Autofac.Extras.DynamicProxy.RegistrationExtensions.InterceptorsPropertyName";

    /// <summary>
    /// The metadata key for interceptor services read from attributes when class interception is enabled.
    /// </summary>
    internal const string AttributeInterceptorsPropertyName = "Autofac.Extras.DynamicProxy.RegistrationExtensions.AttributeInterceptorsPropertyName";

    /// <summary>
    /// The proxy generator. Every proxy shares it so each generated proxy type is cached once.
    /// </summary>
    internal static readonly ProxyGenerator ProxyGenerator = new();

    private static readonly IEnumerable<Service> _emptyServices = Enumerable.Empty<Service>();

    /// <summary>
    /// Adds interceptor services to registration metadata, after any already there.
    /// </summary>
    /// <param name="metadata">The registration metadata.</param>
    /// <param name="interceptorServices">The interceptor services to add.</param>
    /// <param name="metadataKey">The metadata key holding the interceptor services.</param>
    internal static void AddInterceptorServicesToMetadata(
        IDictionary<string, object?> metadata,
        IEnumerable<Service> interceptorServices,
        string metadataKey)
    {
        if (metadata.TryGetValue(metadataKey, out var existing) && existing is IEnumerable<Service> existingServices)
        {
            metadata[metadataKey] = existingServices.Concat(interceptorServices).Distinct();
        }
        else
        {
            metadata.Add(metadataKey, interceptorServices);
        }
    }

    /// <summary>
    /// Removes the parameters class interception added for the proxy constructor, so they do not reach decorators.
    /// </summary>
    /// <param name="context">
    /// The resolve request context.
    /// </param>
    /// <param name="applied">
    /// The parameters set before the proxy was activated.
    /// </param>
    /// <param name="originalParameters">
    /// The parameters before class interception added its own.
    /// </param>
    /// <param name="proxyParameters">
    /// The parameters class interception added.
    /// </param>
    internal static void RemoveProxyParameters(ResolveRequestContext context, Parameter[] applied, IEnumerable<Parameter> originalParameters, List<Parameter> proxyParameters)
    {
        // Later handlers may have replaced the parameters; keep their changes and
        // remove only what was added here.
        if (ReferenceEquals(context.Parameters, applied))
        {
            context.ChangeParameters(originalParameters);
        }
        else
        {
            context.ChangeParameters(context.Parameters.Where(p => !proxyParameters.Contains(p)).ToArray());
        }
    }

    /// <summary>
    /// Gets the interceptor services for a registration, from its metadata and the attributes on its
    /// implementation type.
    /// </summary>
    /// <param name="registration">The registration whose metadata holds the interceptor services.</param>
    /// <param name="implType">The implementation type, which may carry <see cref="InterceptAttribute"/>.</param>
    /// <returns>The interceptor services.</returns>
    internal static IEnumerable<Service> GetInterceptorServices(IComponentRegistration registration, Type implType)
    {
        var result = _emptyServices;

        if (registration.Metadata.TryGetValue(InterceptorsPropertyName, out var services) && services is IEnumerable<Service> existingPropertyServices)
        {
            result = result.Concat(existingPropertyServices);
        }

        return (registration.Metadata.TryGetValue(AttributeInterceptorsPropertyName, out services) && services is IEnumerable<Service> existingAttributeServices)
            ? result.Concat(existingAttributeServices)
            : result.Concat(GetInterceptorServicesFromAttributes(implType));
    }

    /// <summary>
    /// Gets the interceptor services named by <see cref="InterceptAttribute"/> on a type and its interfaces.
    /// </summary>
    /// <param name="implType">The implementation type.</param>
    /// <returns>The interceptor services.</returns>
    internal static IEnumerable<Service> GetInterceptorServicesFromAttributes(Type implType)
    {
        var implTypeInfo = implType.GetTypeInfo();
        if (!implTypeInfo.IsClass)
        {
            return Enumerable.Empty<Service>();
        }

        var classAttributeServices = implTypeInfo
            .GetCustomAttributes(typeof(InterceptAttribute), true)
            .Cast<InterceptAttribute>()
            .Select(att => att.InterceptorService);

        var interfaceAttributeServices = implType
            .GetInterfaces()
            .SelectMany(i => i.GetTypeInfo().GetCustomAttributes(typeof(InterceptAttribute), true))
            .Cast<InterceptAttribute>()
            .Select(att => att.InterceptorService);

        return classAttributeServices.Concat(interfaceAttributeServices);
    }

    /// <summary>
    /// Adds middleware that replaces each activated instance with an interface proxy.
    /// </summary>
    /// <param name="pipeline">The registration's resolve pipeline.</param>
    /// <param name="options">Proxy generation options, or <see langword="null"/> for the defaults.</param>
    /// <param name="shouldIntercept">
    /// A predicate on the activated instance's type deciding whether to proxy it, or
    /// <see langword="null"/> to proxy every instance.
    /// </param>
    internal static void UseInterfaceInterception(IResolvePipelineBuilder pipeline, ProxyGenerationOptions? options, Func<Type, bool>? shouldIntercept)
    {
        pipeline.Use(PipelinePhase.Activation, MiddlewareInsertionMode.StartOfPhase, (ctx, next) =>
        {
            next(ctx);

            // The instance won't ever _practically_ be null by the time it gets here.
            var implementationType = ctx.Instance!.GetType();

            // Interface interception happens at resolve time, so the predicate is
            // evaluated against the actual implementation type being returned. When
            // it rejects the type the instance is returned unproxied; the
            // interface-only guard is also skipped because no proxy is created.
            if (shouldIntercept != null && !shouldIntercept(implementationType))
            {
                return;
            }

            EnsureInterfaceInterceptionApplies(ctx.Service, ctx.Registration);

            var proxiedInterfaces = implementationType
                .GetInterfaces()
                .Where(ProxyUtil.IsAccessible)
                .ToArray();

            if (proxiedInterfaces.Length == 0)
            {
                return;
            }

            var theInterface = proxiedInterfaces[0];
            var interfaces = proxiedInterfaces.Skip(1).ToArray();

            var interceptors = GetInterceptorServices(ctx.Registration, implementationType)
                .Select(s => ctx.ResolveService(s))
                .Cast<IInterceptor>()
                .ToArray();

            ctx.Instance = options == null
                ? ProxyGenerator.CreateInterfaceProxyWithTarget(theInterface, interfaces, ctx.Instance, interceptors)
                : ProxyGenerator.CreateInterfaceProxyWithTarget(theInterface, interfaces, ctx.Instance, options, interceptors);
        });
    }

    private static void EnsureInterfaceInterceptionApplies(Service service, IComponentRegistration componentRegistration)
    {
        // Only the service actually being resolved needs to be a public interface.
        // A registration may expose additional services (for example, the concrete
        // type alongside an interface when scanning with AsClosedTypesOf) that are
        // not interfaces; those are irrelevant when interception is applied to an
        // interface service. See issue #27.
        if (service is IServiceWithType serviceWithType &&
            (!serviceWithType.ServiceType.GetTypeInfo().IsInterface || !ProxyUtil.IsAccessible(serviceWithType.ServiceType)))
        {
            throw new InvalidOperationException(
                string.Format(
                    CultureInfo.CurrentCulture,
                    RegistrationExtensionsResources.InterfaceProxyingOnlySupportsInterfaceServices,
                    componentRegistration));
        }
    }
}
