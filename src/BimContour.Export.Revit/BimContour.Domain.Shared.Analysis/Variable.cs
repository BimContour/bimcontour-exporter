using System.Collections.Generic;

namespace BimContour.Domain.Shared.Analysis;

internal sealed class Variable
{
	public string Name { get; set; }

	public string Value { get; set; }

	public List<string> Values { get; set; }

	public string Formula { get; set; }

	public Variable()
	{
	}

	public Variable(string name, string value, List<string> values, string formula)
	{
		Name = name;
		Value = value;
		Values = values;
		Formula = formula;
	}
}
