using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.IdentityModel.Tokens;

internal class TokenContext
{
	public Guid ActivityId { get; set; } = Guid.Empty;

	public bool CaptureLogs { get; set; }

	public ICollection<string> Logs { get; private set; } = new Collection<string>();

	public TokenContext()
	{
	}

	public TokenContext(Guid activityId)
	{
		ActivityId = activityId;
	}
}
