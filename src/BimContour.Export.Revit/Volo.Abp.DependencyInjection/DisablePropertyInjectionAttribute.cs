using System;

namespace Volo.Abp.DependencyInjection;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
internal class DisablePropertyInjectionAttribute : Attribute
{
}
