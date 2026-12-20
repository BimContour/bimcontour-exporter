using System;
using System.Diagnostics;
using PdfSharp.Diagnostics;

namespace PdfSharp.Pdf.Content.Objects;

[DebuggerDisplay("({Name})")]
internal class CName : CObject
{
	private string? _name;

	public string Name
	{
		get
		{
			return _name ?? NRT.ThrowOnNull<string>();
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			if (value[0] != '/')
			{
				throw new ArgumentException(PSSR.NameMustStartWithSlash);
			}
			_name = value;
		}
	}

	public CName()
	{
		_name = "/";
	}

	public CName(string name)
	{
		Name = name;
	}

	public new CName Clone()
	{
		return (CName)Copy();
	}

	public override string? ToString()
	{
		return _name;
	}

	internal override void WriteObject(ContentWriter writer)
	{
		writer.WriteRaw(ToString() + " ");
	}
}
