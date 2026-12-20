using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils;

public class WarningSwallower : IFailuresPreprocessor
{
	public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor)
	{
		IList<FailureMessageAccessor> failureMessages = failuresAccessor.GetFailureMessages();
		List<FailureMessageAccessor> list = new List<FailureMessageAccessor>();
		foreach (FailureMessageAccessor item in failureMessages)
		{
			if (item.GetSeverity() == FailureSeverity.Warning)
			{
				failuresAccessor.DeleteWarning(item);
			}
			else if (item.HasResolutions())
			{
				failuresAccessor.ResolveFailure(item);
			}
			else
			{
				list.Add(item);
			}
		}
		foreach (FailureMessageAccessor item2 in list)
		{
			ICollection<ElementId> failingElementIds = item2.GetFailingElementIds();
			failuresAccessor.DeleteElements(failingElementIds.ToList());
		}
		return FailureProcessingResult.Continue;
	}
}
