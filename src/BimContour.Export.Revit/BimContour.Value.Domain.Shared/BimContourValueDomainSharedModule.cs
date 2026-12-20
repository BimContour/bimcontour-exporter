using System;
using BimContour.Domain.Shared;
using BimContour.Value.Domain.Shared.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Localization.ExceptionHandling;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace BimContour.Value.Domain.Shared;

[DependsOn(new Type[] { typeof(AbpLocalizationModule) })]
[DependsOn(new Type[] { typeof(AbpVirtualFileSystemModule) })]
[DependsOn(new Type[] { typeof(BimContourDomainSharedModule) })]
internal class BimContourValueDomainSharedModule : AbpModule
{
	public override void ConfigureServices(ServiceConfigurationContext context)
	{
		Configure((AbpVirtualFileSystemOptions options) =>
		{
			options.FileSets.AddEmbedded<BimContourValueDomainSharedModule>();
		});
		Configure((AbpLocalizationOptions options) =>
		{
			options.Resources.Add<BimContourValueResource>("ru").AddVirtualJson(typeof(BimContourValueResource).Namespace.Replace('.', '/'));
			options.DefaultResourceType = typeof(BimContourValueResource);
		});
		Configure((AbpExceptionLocalizationOptions options) =>
		{
			options.MapCodeNamespace("BimContourCore.Value.Exceptions", typeof(BimContourValueResource));
		});
	}
}
