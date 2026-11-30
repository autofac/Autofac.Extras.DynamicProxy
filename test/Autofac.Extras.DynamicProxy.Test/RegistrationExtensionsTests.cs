// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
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
}
