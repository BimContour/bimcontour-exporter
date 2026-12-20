using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IHaveUnionModels<T>
{
	List<T> UnionModels { get; set; }
}
