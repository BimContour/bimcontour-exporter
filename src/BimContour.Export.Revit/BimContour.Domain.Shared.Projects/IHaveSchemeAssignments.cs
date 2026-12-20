using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IHaveSchemeAssignments
{
	Dictionary<string, List<Guid>> SchemeAssignments { get; set; }
}
