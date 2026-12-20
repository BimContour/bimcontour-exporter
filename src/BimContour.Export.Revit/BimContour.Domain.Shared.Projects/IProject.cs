using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface IProject<TFolder> : IProjectNode<TFolder>
{
	Guid Id { get; }

	Guid CompanyId { get; set; }

	string Currency { get; set; }

	DateTime? StartDate { get; set; }

	DateTime? EndDate { get; set; }

	Dictionary<Guid, string> Users { get; set; }

	string ConcurrencyStamp { get; set; }
}
