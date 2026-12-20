using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IResolveSchemesByKind
{
	IReadOnlyCollection<string> SchemeKinds { get; }

	List<Guid> ResolveSchemeIds(IReadOnlyList<IHaveSchemeAssignments> path, string kind);
}
