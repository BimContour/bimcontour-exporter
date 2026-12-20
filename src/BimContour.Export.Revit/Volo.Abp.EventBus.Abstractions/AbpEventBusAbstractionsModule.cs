using System;
using Volo.Abp.Modularity;
using Volo.Abp.ObjectExtending;

namespace Volo.Abp.EventBus.Abstractions;

[DependsOn(new Type[] { typeof(AbpObjectExtendingModule) })]
internal class AbpEventBusAbstractionsModule : AbpModule
{
}
