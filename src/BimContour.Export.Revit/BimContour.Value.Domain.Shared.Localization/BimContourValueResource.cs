using System;
using BimContour.Domain.Shared.JsonLocalization;
using Volo.Abp.Localization;

namespace BimContour.Value.Domain.Shared.Localization;

[LocalizationResourceName("BimContourValueApplication")]
[InheritResource(new Type[] { typeof(BimContourResource) })]
internal class BimContourValueResource
{
	private const string ClientSideLocalizationResourceName = "BimContourValueApplication";

	public static readonly string MadeInBimContourCore = "MadeInBimContourCore";
}
