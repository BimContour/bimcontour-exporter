using System.Collections.Generic;

namespace BimContour.Export.Domain.Selector;

public interface ISelector
{
	void SelectElements(List<(object, object, object)> elementInfos, object uidoc);
}
