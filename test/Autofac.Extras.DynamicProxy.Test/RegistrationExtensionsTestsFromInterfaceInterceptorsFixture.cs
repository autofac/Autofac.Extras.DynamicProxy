// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Autofac.Core;
using Castle.DynamicProxy;

namespace Autofac.Extras.DynamicProxy.Test;

public class RegistrationExtensionsTestsFromInterfaceInterceptorsFixture
{
    internal interface IInternalInterface
    {
        string InternalMethod();
    }

    public interface IPublicInterface
    {
        string PublicMethod();
    }

    private interface IPrivateInterface
    {
        string PrivateMethod();
    }

    public class Interceptable : IPublicInterface, IInternalInterface, IPrivateInterface
    {
        public string InternalMethod()
        {
            throw new NotImplementedException();
        }

        public string PrivateMethod()
        {
            throw new NotImplementedException();
        }

        public string PublicMethod()
        {
            throw new NotImplementedException();
        }
    }

    private class StringMethodInterceptor : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            if (invocation.Method.ReturnType == typeof(string))
            {
                invocation.ReturnValue = "intercepted-" + invocation.Method.Name;
            }
            else
            {
                invocation.Proceed();
            }
        }
    }

    [Fact]
    public void EnableInterfaceInterceptors_NullRegistration()
    {
        IRegistrationBuilder<Interceptable, ConcreteReflectionActivatorData, SingleRegistrationStyle> concrete = null!;
        IRegistrationBuilder<Interceptable, Features.Scanning.ScanningActivatorData, SingleRegistrationStyle> scanning = null!;
        var options = new ProxyGenerationOptions();
        Assert.Throws<ArgumentNullException>(() => concrete.EnableInterfaceInterceptors());
        Assert.Throws<ArgumentNullException>(() => concrete.EnableInterfaceInterceptors(options));
        Assert.Throws<ArgumentNullException>(() => scanning.EnableInterfaceInterceptors());
        Assert.Throws<ArgumentNullException>(() => scanning.EnableInterfaceInterceptors(options));
    }

    [Fact]
    public void InterceptedBy_NullRegistration()
    {
        IRegistrationBuilder<Interceptable, ConcreteReflectionActivatorData, SingleRegistrationStyle>? registration = null!;
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy(new KeyedService("name", typeof(IInterceptor))));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy("name"));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy(typeof(StringMethodInterceptor)));
    }

    [Fact]
    public void InterceptedBy_NullServiceList()
    {
        var builder = new ContainerBuilder();
        var registration = builder
            .RegisterType<Interceptable>()
            .EnableInterfaceInterceptors();

        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Service[])null!));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Service)null!));
    }

    [Fact]
    public void InterceptedBy_NullNameList()
    {
        var builder = new ContainerBuilder();
        var registration = builder
            .RegisterType<Interceptable>()
            .EnableInterfaceInterceptors();

        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((string[])null!));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((string)null!));
    }

    [Fact]
    public void InterceptedBy_NullTypeList()
    {
        var builder = new ContainerBuilder();
        var registration = builder
            .RegisterType<Interceptable>()
            .EnableInterfaceInterceptors();

        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Type[])null!));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Type)null!));
    }
}
