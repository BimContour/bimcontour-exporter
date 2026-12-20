using System.Collections.Generic;
using BimContour.Export.Domain.GeometryData;
using BimContour.Export.Domain.Metadata;

namespace BimContour.Export.Domain.Services;

public interface IGeometryFactory
{
	IDictionary<int, GeometryElementData> FinishAndGetGeometryData(IList<object> elements);

	void ExtractGeometryFromFile(IList<object> objects);

	void FetchElementGeometry(object el, int index);

	byte[] Finish();

	void FetchInstancesGeometry();

	GeomDataModel GetGeometryData(IList<object> elements);
}
