using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Projects;

internal interface ICatalogPrioritiesScheme<TCatalogPriority>
{
	Guid Id { get; }

	string Name { get; set; }

	List<TCatalogPriority> CatalogPriorities { get; set; }
}
