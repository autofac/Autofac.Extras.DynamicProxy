// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Autofac.Features.Scanning;

namespace Autofac.Extras.DynamicProxy.Test;

public class RegistrationExtensionsTestsFromConditionalInterceptionFixture
{
    [AttributeUsage(AttributeTargets.Class)]
    private sealed class InterceptMeAttribute : Attribute
    {
    }

    public interface IPublicInterface
    {
        string PublicMethod();
    }

    [InterceptMe]
    public class Intercepted : IPublicInterface
    {
        public string PublicMethod() => "PublicMethod";
    }

    [Fact]
    public void NullRegistration_Throws()
    {
        IRegistrationBuilder<Intercepted, ConcreteReflectionActivatorData, SingleRegistrationStyle> concrete = null!;
        IRegistrationBuilder<Intercepted, ScanningActivatorData, SingleRegistrationStyle> scanning = null!;
        Func<Type, bool> predicate = _ => true;

        Assert.Throws<ArgumentNullException>(() => concrete.EnableInterfaceInterceptors(predicate));
        Assert.Throws<ArgumentNullException>(() => concrete.EnableClassInterceptors(predicate));
        Assert.Throws<ArgumentNullException>(() => scanning.EnableClassInterceptors(predicate));
    }
}
