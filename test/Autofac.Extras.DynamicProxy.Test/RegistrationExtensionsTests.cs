// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Autofac.Core;
using Autofac.Features.Scanning;
using Castle.DynamicProxy;

namespace Autofac.Extras.DynamicProxy.Test;

public class RegistrationExtensionsTests
{
    public class D
    {
        public D(int i)
        {
            Value = i;
        }

        public int Value
        {
            get; set;
        }

        public virtual int GetValueByMethod()
        {
            return Value;
        }
    }

    [Fact]
    public void EnableClassInterceptors_NullRegistration()
    {
        IRegistrationBuilder<D, ConcreteReflectionActivatorData, SingleRegistrationStyle> concrete = null!;
        IRegistrationBuilder<D, Features.Scanning.ScanningActivatorData, SingleRegistrationStyle> scanning = null!;
        var options = new ProxyGenerationOptions();
        Assert.Throws<ArgumentNullException>(() => concrete.EnableClassInterceptors());
        Assert.Throws<ArgumentNullException>(() => concrete.EnableClassInterceptors(options));
        Assert.Throws<ArgumentNullException>(() => scanning.EnableClassInterceptors());
        Assert.Throws<ArgumentNullException>(() => scanning.EnableClassInterceptors(options));
    }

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
    public void EnableInterfaceInterceptors_DecoratorContainerBuilt()
    {
        var builder = new ContainerBuilder();
        var registration = builder.RegisterDecorator<Decorator, IPublicInterface>();
        builder.Build();

        Assert.Throws<InvalidOperationException>(() => registration.EnableInterfaceInterceptors());
    }

    [Fact]
    public void EnableInterfaceInterceptors_NullDecoratorRegistration()
    {
        IDecoratorRegistrationBuilder<Decorator> registration = null!;
        var options = new ProxyGenerationOptions();
        Assert.Throws<ArgumentNullException>(() => registration.EnableInterfaceInterceptors());
        Assert.Throws<ArgumentNullException>(() => registration.EnableInterfaceInterceptors(options));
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

    internal interface IInternalInterface
    {
        string InternalMethod();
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

    public class Decorator : IPublicInterface
    {
        private readonly IPublicInterface _inner;

        public Decorator(IPublicInterface inner) => _inner = inner;

        public string PublicMethod() => _inner.PublicMethod();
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
    public void EnableInterfaceInterceptors_NullRegistrationWithPredicate()
    {
        IRegistrationBuilder<Intercepted, ConcreteReflectionActivatorData, SingleRegistrationStyle> concrete = null!;
        IRegistrationBuilder<Intercepted, ScanningActivatorData, SingleRegistrationStyle> scanning = null!;
        Func<Type, bool> predicate = _ => true;

        Assert.Throws<ArgumentNullException>(() => concrete.EnableInterfaceInterceptors(predicate));
        Assert.Throws<ArgumentNullException>(() => concrete.EnableClassInterceptors(predicate));
        Assert.Throws<ArgumentNullException>(() => scanning.EnableClassInterceptors(predicate));
    }

    [Fact]
    public void InterceptedBy_DecoratorContainerBuilt()
    {
        var builder = new ContainerBuilder();
        var registration = builder.RegisterDecorator<Decorator, IPublicInterface>();
        builder.Build();

        Assert.Throws<InvalidOperationException>(() => registration.InterceptedBy(typeof(StringMethodInterceptor)));
    }

    [Fact]
    public void InterceptedBy_DecoratorNullNameList()
    {
        var registration = new ContainerBuilder().RegisterDecorator<Decorator, IPublicInterface>();

        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((string[])null!));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((string)null!));
    }

    [Fact]
    public void InterceptedBy_DecoratorNullServiceList()
    {
        var registration = new ContainerBuilder().RegisterDecorator<Decorator, IPublicInterface>();

        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Service[])null!));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Service)null!));
    }

    [Fact]
    public void InterceptedBy_DecoratorNullTypeList()
    {
        var registration = new ContainerBuilder().RegisterDecorator<Decorator, IPublicInterface>();

        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Type[])null!));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy((Type)null!));
    }

    [Fact]
    public void InterceptedBy_NullDecoratorRegistration()
    {
        IDecoratorRegistrationBuilder<Decorator> registration = null!;
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy(new KeyedService("name", typeof(IInterceptor))));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy("name"));
        Assert.Throws<ArgumentNullException>(() => registration.InterceptedBy(typeof(StringMethodInterceptor)));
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
