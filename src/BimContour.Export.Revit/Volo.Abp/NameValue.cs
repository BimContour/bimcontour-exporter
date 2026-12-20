using System;

namespace Volo.Abp;

[Serializable]
internal class NameValue : NameValue<string>
{
	public NameValue()
	{
	}

	public NameValue(string name, string value)
	{
		Name = name;
		Value = value;
	}
}
[Serializable]
internal class NameValue<T>
{
	public string Name { get; set; }

	public T Value { get; set; }

	public NameValue()
	{
	}

	public NameValue(string name, T value)
	{
		Name = name;
		Value = value;
	}
}
