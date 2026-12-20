namespace Volo.Abp.Bundling;

internal interface IBundleContributor
{
	void AddScripts(BundleContext context);

	void AddStyles(BundleContext context);
}
