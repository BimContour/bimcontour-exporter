using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IFolder<TFolder>
{
	List<TFolder> Folders { get; set; }
}
