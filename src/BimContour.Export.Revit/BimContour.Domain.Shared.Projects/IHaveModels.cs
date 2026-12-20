using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IHaveModels<TModel>
{
	List<TModel> Models { get; set; }
}
