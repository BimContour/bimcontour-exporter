namespace Volo.Abp.Data;

internal interface IHasExtraProperties
{
	ExtraPropertyDictionary ExtraProperties { get; }
}
