using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IHaveFiles<TFile>
{
	List<TFile> Files { get; set; }
}
