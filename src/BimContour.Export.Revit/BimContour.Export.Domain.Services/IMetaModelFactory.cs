using System.Collections.Generic;
using BimContour.Export.Domain.Metadata;

namespace BimContour.Export.Domain.Services;

public interface IMetaModelFactory
{
	void FetchMetamodelData(MetaModel metaModel);

	void FetchLevelsData(List<MetaModelLevel> levels);

	IList<object> FetchElementsGuids();

	int GetTotalElementsCount();
}
