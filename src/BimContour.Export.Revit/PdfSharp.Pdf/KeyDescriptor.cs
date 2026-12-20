using System;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Pdf;

internal sealed class KeyDescriptor
{
	public string Version { get; set; }

	public KeyType KeyType { get; set; }

	public string KeyValue { get; set; }

	public string FixedValue { get; }

	public Type ObjectType { get; set; }

	public bool CanBeIndirect => (KeyType & KeyType.MustNotBeIndirect) == 0;

	public KeyDescriptor(KeyInfoAttribute attribute)
	{
		Version = attribute.Version;
		KeyType = attribute.KeyType;
		FixedValue = attribute.FixedValue;
		ObjectType = attribute.ObjectType;
		if (Version == "")
		{
			Version = "1.0";
		}
	}

	public Type GetValueType()
	{
		Type type = ObjectType;
		if (type == null)
		{
			switch (KeyType & KeyType.TypeMask)
			{
			case KeyType.Name:
				type = typeof(PdfName);
				break;
			case KeyType.String:
				type = typeof(PdfString);
				break;
			case KeyType.Boolean:
				type = typeof(PdfBoolean);
				break;
			case KeyType.Integer:
				type = typeof(PdfInteger);
				break;
			case KeyType.Real:
				type = typeof(PdfReal);
				break;
			case KeyType.Date:
				type = typeof(PdfDate);
				break;
			case KeyType.Rectangle:
				type = typeof(PdfRectangle);
				break;
			case KeyType.Array:
				type = typeof(PdfArray);
				break;
			case KeyType.Dictionary:
				type = typeof(PdfDictionary);
				break;
			case KeyType.Stream:
				type = typeof(PdfDictionary);
				break;
			case KeyType.NumberTree:
				type = typeof(PdfNumberTreeNode);
				break;
			case KeyType.NameTree:
				type = typeof(PdfNameTreeNode);
				break;
			case KeyType.FileSpecification:
				type = typeof(PdfFileSpecification);
				break;
			case KeyType.NameOrArray:
				throw new NotImplementedException("KeyType.NameOrArray");
			case KeyType.ArrayOrDictionary:
				throw new NotImplementedException("KeyType.ArrayOrDictionary");
			case KeyType.StreamOrArray:
				throw new NotImplementedException("KeyType.StreamOrArray");
			case KeyType.ArrayOrNameOrString:
				return null;
			}
		}
		return type;
	}
}
