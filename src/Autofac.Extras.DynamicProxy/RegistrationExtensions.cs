// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Autofac.Core;
using Autofac.Core.Resolving.Pipeline;
using Autofac.Features.Scanning;
using Castle.DynamicProxy;

namespace Autofac.Extras.DynamicProxy;

/// <summary>
/// Adds registration syntax to the <see cref="ContainerBuilder"/> type.
/// </summary>
public static partial class RegistrationExtensions
{
    /// <summary>
    /// Enable class interception on the target type. Interceptors will be
    /// determined via <see cref="InterceptAttribute"/> on the class or added
    /// with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> registration)
    {
        return EnableClassInterceptors(registration, ProxyGenerationOptions.Default);
    }

    /// <summary>
    /// Enable class interception on the target type, conditionally based on the
    /// implementation type. Interceptors will be determined via
    /// <see cref="InterceptAttribute"/> on the class or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="shouldIntercept">
    /// A predicate, evaluated against each candidate implementation type, that
    /// determines whether interception is applied. Types for which the
    /// predicate returns <see langword="false" /> are registered without
    /// interception.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> registration,
        Func<Type, bool> shouldIntercept)
    {
        return EnableClassInterceptors(registration, ProxyGenerationOptions.Default, shouldIntercept);
    }

    /// <summary>
    /// Enable class interception on the target type. Interceptors will be
    /// determined via <see cref="InterceptAttribute"/> on the class or added
    /// with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TConcreteReflectionActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> registration)
        where TConcreteReflectionActivatorData : ConcreteReflectionActivatorData
    {
        return EnableClassInterceptors(registration, ProxyGenerationOptions.Default);
    }

    /// <summary>
    /// Enable class interception on the target type, conditionally based on the
    /// implementation type. Interceptors will be determined via
    /// <see cref="InterceptAttribute"/> on the class or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TConcreteReflectionActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="shouldIntercept">
    /// A predicate, evaluated against the implementation type, that determines
    /// whether interception is applied. When the predicate returns
    /// <see langword="false" /> the type is registered without interception.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> registration,
        Func<Type, bool> shouldIntercept)
        where TConcreteReflectionActivatorData : ConcreteReflectionActivatorData
    {
        return EnableClassInterceptors(registration, ProxyGenerationOptions.Default, shouldIntercept);
    }

    /// <summary>
    /// Enable class interception on the target type with specific options and
    /// additional interfaces. Interceptors will be determined via
    /// <see cref="InterceptAttribute"/> on the class or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="options">
    /// Proxy generation options to apply.
    /// </param>
    /// <param name="additionalInterfaces">
    /// Additional interface types. Calls to their members will be proxied as well.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> registration,
        ProxyGenerationOptions options,
        params Type[] additionalInterfaces)
    {
        return EnableClassInterceptors(registration, options, null, additionalInterfaces);
    }

    /// <summary>
    /// Enable class interception on the target type, conditionally based on the
    /// implementation type, with specific options and additional interfaces.
    /// Interceptors will be determined via <see cref="InterceptAttribute"/> on
    /// the class or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="options">
    /// Proxy generation options to apply.
    /// </param>
    /// <param name="shouldIntercept">
    /// An optional predicate, evaluated against each candidate implementation type,
    /// that determines whether interception is applied. Types for which the predicate
    /// returns <see langword="false" /> are registered without interception. When
    /// <see langword="null" /> all types are intercepted.
    /// </param>
    /// <param name="additionalInterfaces">Additional interface types. Calls to their members will be proxied as well.</param>
    /// <returns>Registration builder allowing the registration to be configured.</returns>
    public static IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, ScanningActivatorData, TRegistrationStyle> registration,
        ProxyGenerationOptions options,
        Func<Type, bool>? shouldIntercept,
        params Type[] additionalInterfaces)
    {
        if (registration == null)
        {
            throw new ArgumentNullException(nameof(registration));
        }

        registration.ActivatorData.ConfigurationActions.Add((t, rb) => rb.EnableClassInterceptors(options, shouldIntercept, additionalInterfaces));
        return registration;
    }

    /// <summary>
    /// Enable class interception on the target type with specific options and
    /// additional interfaces. Interceptors will be determined via
    /// <see cref="InterceptAttribute"/> on the class or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TConcreteReflectionActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="options">
    /// Proxy generation options to apply.
    /// </param>
    /// <param name="additionalInterfaces">
    /// Additional interface types. Calls to their members will be proxied as well.
    /// </param>
    /// <returns>Registration builder allowing the registration to be configured.</returns>
    public static IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> registration,
        ProxyGenerationOptions options,
        params Type[] additionalInterfaces)
        where TConcreteReflectionActivatorData : ConcreteReflectionActivatorData
    {
        return EnableClassInterceptors(registration, options, null, additionalInterfaces);
    }

    /// <summary>
    /// Enable class interception on the target type, conditionally based on the
    /// implementation type, with specific options and additional interfaces.
    /// Interceptors will be determined via <see cref="InterceptAttribute"/> on
    /// the class or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// Only virtual methods can be intercepted this way.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TConcreteReflectionActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="options">
    /// Proxy generation options to apply.
    /// </param>
    /// <param name="shouldIntercept">
    /// An optional predicate, evaluated against the implementation type, that
    /// determines whether interception is applied. When the predicate returns
    /// <see langword="false" /> the type is registered without interception. When
    /// <see langword="null" /> the type is intercepted.
    /// </param>
    /// <param name="additionalInterfaces">
    /// Additional interface types. Calls to their members will be proxied as well.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> EnableClassInterceptors<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle>(
        this IRegistrationBuilder<TLimit, TConcreteReflectionActivatorData, TRegistrationStyle> registration,
        ProxyGenerationOptions options,
        Func<Type, bool>? shouldIntercept,
        params Type[] additionalInterfaces)
        where TConcreteReflectionActivatorData : ConcreteReflectionActivatorData
    {
        if (registration == null)
        {
            throw new ArgumentNullException(nameof(registration));
        }

        // Class interception rewrites the implementation type to a proxy
        // subclass at registration time, so the decision to intercept is made
        // here, per type. When the predicate rejects the type the registration
        // is left untouched.
        if (shouldIntercept != null && !shouldIntercept(registration.ActivatorData.ImplementationType))
        {
            return registration;
        }

        var proxiedType = registration.ActivatorData.ImplementationType;

        registration.ActivatorData.ImplementationType =
            ProxyHelpers.ProxyGenerator.ProxyBuilder.CreateClassProxyType(
                proxiedType,
                additionalInterfaces ?? Type.EmptyTypes,
                options);

        var interceptorServices = ProxyHelpers.GetInterceptorServicesFromAttributes(registration.ActivatorData.ImplementationType);
        ProxyHelpers.AddInterceptorServicesToMetadata(registration.RegistrationData.Metadata, interceptorServices, ProxyHelpers.AttributeInterceptorsPropertyName);

        // The generated proxy constructors don't carry the default values of the
        // parameters they mirror. Those are read from the type being proxied,
        // once, the first time something is resolved - the number of arguments
        // the proxy takes for itself isn't known until the parameters supplying
        // them have been built.
        ProxiedDefaultValueParameter? proxiedDefaultValues = null;

        // The proxy arguments are positional, so they must reach only the proxy's
        // own constructor. Removing them afterward keeps them away from decorators,
        // which receive the component's request parameters (issue #78).
        registration.ConfigurePipeline(p => p.Use(PipelinePhase.ParameterSelection, (context, next) =>
        {
            var originalParameters = context.Parameters;
            var proxyParameters = new List<Parameter>();
            var index = 0;

            if (options.HasMixins)
            {
                foreach (var mixin in options.MixinData.Mixins)
                {
                    proxyParameters.Add(new PositionalParameter(index++, mixin));
                }
            }

            proxyParameters.Add(new PositionalParameter(index++, ProxyHelpers.GetInterceptorServices(context.Registration, registration.ActivatorData.ImplementationType)
                .Select(s => context.ResolveService(s))
                .Cast<IInterceptor>()
                .ToArray()));

            if (options.Selector != null)
            {
                proxyParameters.Add(new PositionalParameter(index, options.Selector));
            }

            proxiedDefaultValues ??= new ProxiedDefaultValueParameter(
                registration.ActivatorData.ImplementationType,
                proxiedType,
                registration.ActivatorData.ConfiguredParameters,
                proxyParameters.Count);

            var applied = proxyParameters
                .Concat(originalParameters)
                .Append(proxiedDefaultValues)
                .ToArray();
            context.ChangeParameters(applied);
            next(context);

            proxyParameters.Add(proxiedDefaultValues);
            ProxyHelpers.RemoveProxyParameters(context, applied, originalParameters, proxyParameters);
        }));

        return registration;
    }

    /// <summary>
    /// Enable interface interception on the target type. Interceptors will be
    /// determined via <see cref="InterceptAttribute"/> on the class or
    /// interface, or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TSingleRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="options">
    /// Proxy generation options to apply.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, TActivatorData, TSingleRegistrationStyle> EnableInterfaceInterceptors<TLimit, TActivatorData, TSingleRegistrationStyle>(
        this IRegistrationBuilder<TLimit, TActivatorData, TSingleRegistrationStyle> registration, ProxyGenerationOptions? options = null)
    {
        return EnableInterfaceInterceptors(registration, options, null);
    }

    /// <summary>
    /// Enable interface interception on the target type, conditionally based on
    /// the resolved implementation type. Interceptors will be determined via
    /// <see cref="InterceptAttribute"/> on the class or interface, or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TSingleRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="shouldIntercept">
    /// A predicate, evaluated against the resolved implementation type, that
    /// determines whether interception is applied. When the predicate returns
    /// <see langword="false" /> the resolved instance is returned without a proxy.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, TActivatorData, TSingleRegistrationStyle> EnableInterfaceInterceptors<TLimit, TActivatorData, TSingleRegistrationStyle>(
        this IRegistrationBuilder<TLimit, TActivatorData, TSingleRegistrationStyle> registration,
        Func<Type, bool> shouldIntercept)
    {
        return EnableInterfaceInterceptors(registration, null, shouldIntercept);
    }

    /// <summary>
    /// Enable interface interception on the target type, conditionally based on
    /// the resolved implementation type, with specific options. Interceptors
    /// will be determined via <see cref="InterceptAttribute"/> on the class or
    /// interface, or added with
    /// <see cref="InterceptedBy{TLimit, TActivatorData, TStyle}(IRegistrationBuilder{TLimit, TActivatorData, TStyle},string[])"/>.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TSingleRegistrationStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="registration">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="options">
    /// Proxy generation options to apply.
    /// </param>
    /// <param name="shouldIntercept">
    /// A predicate, evaluated against the resolved implementation type, that
    /// determines whether interception is applied. When the predicate returns
    /// <see langword="false" /> the resolved instance is returned without a proxy.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    public static IRegistrationBuilder<TLimit, TActivatorData, TSingleRegistrationStyle> EnableInterfaceInterceptors<TLimit, TActivatorData, TSingleRegistrationStyle>(
        this IRegistrationBuilder<TLimit, TActivatorData, TSingleRegistrationStyle> registration,
        ProxyGenerationOptions? options,
        Func<Type, bool>? shouldIntercept)
    {
        if (registration == null)
        {
            throw new ArgumentNullException(nameof(registration));
        }

        registration.ConfigurePipeline(p => ProxyHelpers.UseInterfaceInterception(p, options, shouldIntercept));

        return registration;
    }

    /// <summary>
    /// Assigns a list of interceptor services to a registration by service.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="builder">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="interceptorServices">
    /// The interceptor services.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="builder"/> or <paramref name="interceptorServices"/> is <see langword="null"/>.
    /// </exception>
    public static IRegistrationBuilder<TLimit, TActivatorData, TStyle> InterceptedBy<TLimit, TActivatorData, TStyle>(
        this IRegistrationBuilder<TLimit, TActivatorData, TStyle> builder,
        params Service[] interceptorServices)
    {
        if (builder == null)
        {
            throw new ArgumentNullException(nameof(builder));
        }

        if (interceptorServices == null || interceptorServices.Any(s => s == null))
        {
            throw new ArgumentNullException(nameof(interceptorServices));
        }

        ProxyHelpers.AddInterceptorServicesToMetadata(builder.RegistrationData.Metadata, interceptorServices, ProxyHelpers.InterceptorsPropertyName);

        return builder;
    }

    /// <summary>
    /// Assigns a list of interceptor services to a registration by name.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="builder">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="interceptorServiceNames">
    /// The names of the interceptor services.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="builder"/> or <paramref name="interceptorServiceNames"/> is <see langword="null"/>.
    /// </exception>
    public static IRegistrationBuilder<TLimit, TActivatorData, TStyle> InterceptedBy<TLimit, TActivatorData, TStyle>(
        this IRegistrationBuilder<TLimit, TActivatorData, TStyle> builder,
        params string[] interceptorServiceNames)
    {
        if (interceptorServiceNames == null || interceptorServiceNames.Any(n => n == null))
        {
            throw new ArgumentNullException(nameof(interceptorServiceNames));
        }

        return InterceptedBy(builder, interceptorServiceNames.Select(n => new KeyedService(n, typeof(IInterceptor))).ToArray());
    }

    /// <summary>
    /// Assigns a list of interceptor services to a registration by interceptor
    /// type.
    /// </summary>
    /// <typeparam name="TLimit">
    /// Registration limit type.
    /// </typeparam>
    /// <typeparam name="TActivatorData">
    /// Activator data type.
    /// </typeparam>
    /// <typeparam name="TStyle">
    /// Registration style.
    /// </typeparam>
    /// <param name="builder">
    /// Registration to apply interception to.
    /// </param>
    /// <param name="interceptorServiceTypes">
    /// The types of the interceptor services.
    /// </param>
    /// <returns>
    /// Registration builder allowing the registration to be configured.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="builder"/> or <paramref name="interceptorServiceTypes"/> is <see langword="null"/>.
    /// </exception>
    public static IRegistrationBuilder<TLimit, TActivatorData, TStyle> InterceptedBy<TLimit, TActivatorData, TStyle>(
        this IRegistrationBuilder<TLimit, TActivatorData, TStyle> builder,
        params Type[] interceptorServiceTypes)
    {
        if (interceptorServiceTypes == null || interceptorServiceTypes.Any(t => t == null))
        {
            throw new ArgumentNullException(nameof(interceptorServiceTypes));
        }

        return InterceptedBy(builder, interceptorServiceTypes.Select(t => new TypedService(t)).ToArray());
    }
}
