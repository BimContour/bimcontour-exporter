using System;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.Validation;

namespace Volo.Abp.ObjectExtending;

[DependsOn(new Type[]
{
	typeof(AbpLocalizationAbstractionsModule),
	typeof(AbpValidationAbstractionsModule)
})]
internal class AbpObjectExtendingModule : AbpModule
{
}
