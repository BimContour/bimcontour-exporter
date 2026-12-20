using System;
using System.Collections.Generic;

public interface IElementsNodeDto
{
	List<Guid> GenElementGuids();

	string GenElementGuidsString();
}
