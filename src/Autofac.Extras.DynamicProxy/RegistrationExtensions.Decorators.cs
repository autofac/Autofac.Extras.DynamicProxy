// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Autofac.Core;
using Castle.DynamicProxy;

namespace Autofac.Extras.DynamicProxy;

/// <content>
/// Adds interception syntax to decorator registrations.
/// </content>
public static partial class RegistrationExtensions
{
    /// <summary>
    /// Enable interface interception on a decorator. Interceptors will be
    /// determined via <see cref="InterceptAttribute"/> on the decorator or its
    /// interfaces, or added with
    /// <see cref="InterceptedBy{TLimit}(IDecoratorRegistrationBuilder{TLimit}, Service[])"/>.
    /// </summary>
    /// <typeparam name="TLimit">
    /// The most specific type to which instances of the decorator can be cast.
    /// </typeparam>
    /// <param name="registration">
    /// Decorator registration to apply interception to.
    /// </param>
    /// <param name="options">
    /// Proxy generation options to apply.
    /// </param>
    /// <returns>
    /// Decorator registration builder allowing the registration to be configured.
    /// </returns>
    /// <remarks>
    /// The proxy wraps this decorator, not the component it decorates, so each
    /// can be intercepted independently.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="registration"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the container has already been built.
    /// </exception>
    public static IDecoratorRegistrationBuilder<TLimit> EnableInterfaceInterceptors<TLimit>(
        this IDecoratorRegistrationBuilder<TLimit> registration,
        ProxyGenerationOptions? options = null)
    {
        if (registration == null)
        {
            throw new ArgumentNullException(nameof(registration));
        }

        return registration.ConfigurePipeline(p => ProxyHelpers.UseInterfaceInterception(p, options, null));
    }

    /// <summary>
    /// Assigns a list of interceptor services to a decorator registration by service.
    /// </summary>
    /// <typeparam name="TLimit">
    /// The most specific type to which instances of the decorator can be cast.
    /// </typeparam>
    /// <param name="registration">
    /// Decorator registration to apply interception to.
    /// </param>
    /// <param name="interceptorServices">
    /// The interceptor services.
    /// </param>
    /// <returns>
    /// Decorator registration builder allowing the registration to be configured.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="registration"/> or <paramref name="interceptorServices"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the container has already been built.
    /// </exception>
    public static IDecoratorRegistrationBuilder<TLimit> InterceptedBy<TLimit>(
        this IDecoratorRegistrationBuilder<TLimit> registration,
        params Service[] interceptorServices)
    {
        if (registration == null)
        {
            throw new ArgumentNullException(nameof(registration));
        }

        if (interceptorServices == null || interceptorServices.Any(s => s == null))
        {
            throw new ArgumentNullException(nameof(interceptorServices));
        }

        ProxyHelpers.AddInterceptorServicesToMetadata(registration.Metadata, interceptorServices, ProxyHelpers.InterceptorsPropertyName);

        return registration;
    }

    /// <summary>
    /// Assigns a list of interceptor services to a decorator registration by name.
    /// </summary>
    /// <typeparam name="TLimit">
    /// The most specific type to which instances of the decorator can be cast.
    /// </typeparam>
    /// <param name="registration">
    /// Decorator registration to apply interception to.
    /// </param>
    /// <param name="interceptorServiceNames">
    /// The names of the interceptor services.
    /// </param>
    /// <returns>
    /// Decorator registration builder allowing the registration to be configured.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="registration"/> or <paramref name="interceptorServiceNames"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the container has already been built.
    /// </exception>
    public static IDecoratorRegistrationBuilder<TLimit> InterceptedBy<TLimit>(
        this IDecoratorRegistrationBuilder<TLimit> registration,
        params string[] interceptorServiceNames)
    {
        if (interceptorServiceNames == null || interceptorServiceNames.Any(n => n == null))
        {
            throw new ArgumentNullException(nameof(interceptorServiceNames));
        }

        return InterceptedBy(registration, interceptorServiceNames.Select(n => new KeyedService(n, typeof(IInterceptor))).ToArray());
    }

    /// <summary>
    /// Assigns a list of interceptor services to a decorator registration by
    /// interceptor type.
    /// </summary>
    /// <typeparam name="TLimit">
    /// The most specific type to which instances of the decorator can be cast.
    /// </typeparam>
    /// <param name="registration">
    /// Decorator registration to apply interception to.
    /// </param>
    /// <param name="interceptorServiceTypes">
    /// The types of the interceptor services.
    /// </param>
    /// <returns>
    /// Decorator registration builder allowing the registration to be configured.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="registration"/> or <paramref name="interceptorServiceTypes"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the container has already been built.
    /// </exception>
    public static IDecoratorRegistrationBuilder<TLimit> InterceptedBy<TLimit>(
        this IDecoratorRegistrationBuilder<TLimit> registration,
        params Type[] interceptorServiceTypes)
    {
        if (interceptorServiceTypes == null || interceptorServiceTypes.Any(t => t == null))
        {
            throw new ArgumentNullException(nameof(interceptorServiceTypes));
        }

        return InterceptedBy(registration, interceptorServiceTypes.Select(t => new TypedService(t)).ToArray());
    }
}
