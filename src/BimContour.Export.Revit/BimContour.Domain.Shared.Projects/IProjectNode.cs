using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IProjectNode<TFolder>
{
	string Name { get; set; }

	List<TFolder> Folders { get; set; }
}
