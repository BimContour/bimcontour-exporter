using System.Collections.Generic;

namespace BimContour.Export.Domain.Services;

public interface IViewExporter
{
	object GetExportView(object document, string viewName, bool useDefaultView3d, List<int> createdDefaultView3DIds);

	void ExportView(object document, object context, string viewName, bool useDefaultView3d, List<int> createdDefaultView3DIds);
}
