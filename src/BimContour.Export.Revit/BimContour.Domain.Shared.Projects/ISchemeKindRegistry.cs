using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface ISchemeKindRegistry
{
	IReadOnlyCollection<string> Kinds { get; }

	bool IsKnown(string kind);
}
