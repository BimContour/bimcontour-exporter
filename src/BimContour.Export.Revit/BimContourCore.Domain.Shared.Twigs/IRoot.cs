using System;
using System.Collections.Generic;

namespace BimContourCore.Domain.Shared.Twigs;

internal interface IRoot
{
	Guid Id { get; set; }

	string Name { get; set; }

	string Type { get; }

	Guid UserId { get; set; }

	string Desc { get; set; }

	string ColorString { get; set; }

	string CodeExp { get; set; }

	bool IsPrivate { get; set; }

	Guid CompanyId { get; set; }

	List<Guid> RootTreeId { get; set; }

	Guid RootTreeGuid { get; set; }

	Dictionary<Guid, string> Users { get; set; }
}
