using BimContour.Domain.Shared.JsonLocalization;
using Volo.Abp.Localization;
using Volo.Abp.Localization.ExceptionHandling;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace BimContour.Domain.Shared;

internal class BimContourDomainSharedModule : AbpModule
{
	public override void ConfigureServices(ServiceConfigurationContext context)
	{
		Configure((AbpVirtualFileSystemOptions options) =>
		{
			options.FileSets.AddEmbedded<BimContourDomainSharedModule>();
		});
		Configure((AbpLocalizationOptions options) =>
		{
			options.Resources.Add<BimContourResource>("ru").AddVirtualJson(typeof(BimContourResource).Namespace.Replace('.', '/'));
			options.DefaultResourceType = typeof(BimContourResource);
		});
		Configure((AbpExceptionLocalizationOptions options) =>
		{
			options.MapCodeNamespace("BimContourCore.Common.Exceptions", typeof(BimContourResource));
		});
	}
}
