// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Reflection;
using Autofac.Core;
using Castle.DynamicProxy;

namespace Autofac.Extras.DynamicProxy.Specification.Test;

public class DecoratorInterceptionTests
{
    public interface IService
    {
        string Describe();
    }

    public interface IGenericService<T>
    {
        string Describe();
    }

    [Fact]
    public void DecoratorAndComponentUseTheirOwnInterceptors()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<Implementation>()
            .As<IService>()
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor));
        builder.RegisterDecorator<Decorator, IService>()
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(DecoratorInterceptor));
        var container = builder.Build();

        Assert.Equal("D[decorator(C[impl])]", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void ClassInterceptedComponentCanBeDecorated()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<VirtualImplementation>()
            .As<IService>()
            .EnableClassInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor));
        builder.RegisterDecorator<Decorator, IService>();
        var container = builder.Build();

        Assert.Equal("decorator(C[impl])", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void ClassInterceptedClassServiceCanBeDecorated()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<ServiceBase>()
            .EnableClassInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor));
        builder.RegisterDecorator<ServiceBaseDecorator, ServiceBase>();
        var container = builder.Build();

        Assert.Equal("decorator(C[impl])", container.Resolve<ServiceBase>().Describe());
    }

    [Fact]
    public void ClassInterceptedComponentCanHaveAnInterceptedDecorator()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<VirtualImplementation>()
            .As<IService>()
            .EnableClassInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor));
        builder.RegisterDecorator<Decorator, IService>()
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(DecoratorInterceptor));
        var container = builder.Build();

        Assert.Equal("D[decorator(C[impl])]", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void ClassInterceptedComponentDecoratorReceivesResolveParameters()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<VirtualImplementation>()
            .As<IService>()
            .EnableClassInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor));
        builder.RegisterDecorator<LabeledDecorator, IService>();
        var container = builder.Build();

        var service = container.Resolve<IService>(new NamedParameter("label", "named"));

        Assert.Equal("named(C[impl])", service.Describe());
    }

    [Fact]
    public void ClassInterceptedComponentDecoratorReceivesParametersEditedInPlaceLaterInPreparing()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<VirtualImplementation>()
            .As<IService>()
            .EnableClassInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor))
            .OnPreparing(e =>
            {
                var parameters = (Parameter[])e.Parameters;
                var index = Array.FindIndex(parameters, p => p is NamedParameter { Name: "label" });
                parameters[index] = new NamedParameter("label", "preparing");
                e.Parameters = parameters;
            });
        builder.RegisterDecorator<LabeledDecorator, IService>();
        var container = builder.Build();

        var service = container.Resolve<IService>(new NamedParameter("label", "caller"));

        Assert.Equal("preparing(C[impl])", service.Describe());
    }

    [Fact]
    public void ClassInterceptedComponentDecoratorReceivesParametersAddedLaterInPreparing()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<VirtualImplementation>()
            .As<IService>()
            .EnableClassInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor))
            .OnPreparing(e => e.Parameters = e.Parameters.Append(new NamedParameter("label", "preparing")));
        builder.RegisterDecorator<LabeledDecorator, IService>();
        var container = builder.Build();

        Assert.Equal("preparing(C[impl])", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void DecoratorOfClassServiceCannotUseInterfaceInterception()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<ServiceBase>();
        builder.RegisterDecorator<ServiceBaseDecorator, ServiceBase>()
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(DecoratorInterceptor));
        var container = builder.Build();

        var ex = Assert.Throws<DependencyResolutionException>(() => container.Resolve<ServiceBase>());
        Assert.IsType<InvalidOperationException>(ex.GetBaseException());
    }

    [Fact]
    public void InterceptedByCalledTwiceAppliesBothInterceptors()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<ComponentInterceptor>();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<Implementation>().As<IService>();
        builder.RegisterDecorator<Decorator, IService>()
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(ComponentInterceptor))
            .InterceptedBy(typeof(DecoratorInterceptor));
        var container = builder.Build();

        Assert.Equal("C[D[decorator(impl)]]", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void InterceptAttributeOnDecoratorSelectsInterceptor()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<Implementation>().As<IService>();
        builder.RegisterDecorator<AttributedDecorator, IService>()
            .EnableInterfaceInterceptors();
        var container = builder.Build();

        Assert.Equal("D[decorator(impl)]", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void InterceptedByNameSelectsKeyedInterceptor()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>().Named<IInterceptor>("decorator-interceptor");
        builder.RegisterType<Implementation>().As<IService>();
        builder.RegisterDecorator<Decorator, IService>()
            .EnableInterfaceInterceptors()
            .InterceptedBy("decorator-interceptor");
        var container = builder.Build();

        Assert.Equal("D[decorator(impl)]", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void InterceptedByServiceSelectsInterceptor()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<Implementation>().As<IService>();
        builder.RegisterDecorator<Decorator, IService>()
            .EnableInterfaceInterceptors()
            .InterceptedBy(new TypedService(typeof(DecoratorInterceptor)));
        var container = builder.Build();

        Assert.Equal("D[decorator(impl)]", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void InterceptionWrapsOnlyTheDecoratorItIsEnabledOn()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<Implementation>().As<IService>();
        builder.RegisterDecorator<Decorator, IService>()
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(DecoratorInterceptor));
        builder.RegisterDecorator<OuterDecorator, IService>();
        var container = builder.Build();

        Assert.Equal("outer(D[decorator(impl)])", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void LambdaDecoratorCanBeIntercepted()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<Implementation>().As<IService>();
        builder.RegisterDecorator<IService>((c, p, inner) => new Decorator(inner))
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(DecoratorInterceptor));
        var container = builder.Build();

        Assert.Equal("D[decorator(impl)]", container.Resolve<IService>().Describe());
    }

    [Fact]
    public void OpenGenericDecoratorCanBeIntercepted()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterGeneric(typeof(GenericImplementation<>)).As(typeof(IGenericService<>));
        builder.RegisterGenericDecorator(typeof(GenericDecorator<>), typeof(IGenericService<>))
            .EnableInterfaceInterceptors()
            .InterceptedBy(typeof(DecoratorInterceptor));
        var container = builder.Build();

        Assert.Equal("D[decorator(impl)]", container.Resolve<IGenericService<int>>().Describe());
        Assert.Equal("D[decorator(impl)]", container.Resolve<IGenericService<string>>().Describe());
    }

    [Fact]
    public void ProxyGenerationOptionsApplyToDecorator()
    {
        var options = new ProxyGenerationOptions { Selector = new NoInterceptorsSelector() };

        var builder = new ContainerBuilder();
        builder.RegisterType<DecoratorInterceptor>();
        builder.RegisterType<Implementation>().As<IService>();
        builder.RegisterDecorator<Decorator, IService>()
            .EnableInterfaceInterceptors(options)
            .InterceptedBy(typeof(DecoratorInterceptor));
        var service = builder.Build().Resolve<IService>();

        Assert.True(ProxyUtil.IsProxy(service));
        Assert.Equal("decorator(impl)", service.Describe());
    }

    public class Implementation : IService
    {
        public string Describe() => "impl";
    }

    public class VirtualImplementation : IService
    {
        public virtual string Describe() => "impl";
    }

    public class LabeledDecorator : IService
    {
        private readonly IService _inner;

        private readonly string _label;

        public LabeledDecorator(IService inner, string label)
        {
            _inner = inner;
            _label = label;
        }

        public string Describe() => $"{_label}({_inner.Describe()})";
    }

    public class Decorator : IService
    {
        private readonly IService _inner;

        public Decorator(IService inner) => _inner = inner;

        public string Describe() => $"decorator({_inner.Describe()})";
    }

    [Intercept(typeof(DecoratorInterceptor))]
    public class AttributedDecorator : Decorator
    {
        public AttributedDecorator(IService inner)
            : base(inner)
        {
        }
    }

    public class OuterDecorator : IService
    {
        private readonly IService _inner;

        public OuterDecorator(IService inner) => _inner = inner;

        public string Describe() => $"outer({_inner.Describe()})";
    }

    public class ServiceBase
    {
        public virtual string Describe() => "impl";
    }

    public class ServiceBaseDecorator : ServiceBase
    {
        private readonly ServiceBase _inner;

        public ServiceBaseDecorator(ServiceBase inner) => _inner = inner;

        public override string Describe() => $"decorator({_inner.Describe()})";
    }

    public class GenericImplementation<T> : IGenericService<T>
    {
        public string Describe() => "impl";
    }

    public class GenericDecorator<T> : IGenericService<T>
    {
        private readonly IGenericService<T> _inner;

        public GenericDecorator(IGenericService<T> inner) => _inner = inner;

        public string Describe() => $"decorator({_inner.Describe()})";
    }

    private class ComponentInterceptor : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            invocation.Proceed();
            invocation.ReturnValue = $"C[{invocation.ReturnValue}]";
        }
    }

    private class DecoratorInterceptor : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            invocation.Proceed();
            invocation.ReturnValue = $"D[{invocation.ReturnValue}]";
        }
    }

    private class NoInterceptorsSelector : IInterceptorSelector
    {
        public IInterceptor[] SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors) => [];
    }
}
