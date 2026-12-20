using PdfSharp.Drawing;

namespace PdfSharp.Charting;

internal sealed class Font : DocumentObject
{
	private bool _superscript;

	private bool _subscript;

	public string Name { get; set; } = "";

	public XUnit Size { get; set; }

	public bool Bold { get; set; }

	public bool Italic { get; set; }

	public Underline Underline { get; set; }

	public XColor Color { get; set; } = XColor.Empty;

	public bool Superscript
	{
		get
		{
			return _superscript;
		}
		set
		{
			if (_superscript != value)
			{
				_superscript = value;
				_subscript = false;
			}
		}
	}

	public bool Subscript
	{
		get
		{
			return _subscript;
		}
		set
		{
			if (_subscript != value)
			{
				_subscript = value;
				_superscript = false;
			}
		}
	}

	public Font()
	{
	}

	internal Font(DocumentObject parent)
		: base(parent)
	{
	}

	public Font(string name, XUnit size)
		: this()
	{
		Name = name;
		Size = size;
	}

	public new Font Clone()
	{
		return (Font)DeepCopy();
	}
}
