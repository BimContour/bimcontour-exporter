using System;
using System.Collections.Generic;
using System.Diagnostics;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Advanced;

[DebuggerDisplay("iref({ObjectNumber}, {GenerationNumber})")]
internal sealed class PdfReference : PdfItem
{
	internal class PdfReferenceComparer : IComparer<PdfReference>
	{
		public int Compare(PdfReference? l, PdfReference? r)
		{
			if (l != null)
			{
				if (r != null)
				{
					return l._objectID.CompareTo(r._objectID);
				}
				return -1;
			}
			return (r != null) ? 1 : 0;
		}
	}

	private PdfObjectID _objectID;

	private long _position;

	private PdfObject _value;

	private PdfDocument? _document;

	public PdfObjectID ObjectID
	{
		get
		{
			return _objectID;
		}
		set
		{
			_objectID = value;
		}
	}

	public int ObjectNumber => _objectID.ObjectNumber;

	public int GenerationNumber => _objectID.GenerationNumber;

	public long Position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
		}
	}

	public PdfObject Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			value.Reference = this;
		}
	}

	public PdfDocument Document
	{
		get
		{
			return _document;
		}
		set
		{
			_document = value;
		}
	}

	internal static PdfReferenceComparer Comparer => new PdfReferenceComparer();

	public PdfReference(PdfObject pdfObject)
	{
		if (pdfObject.Reference != null)
		{
			throw new InvalidOperationException("Must not create iref for an object that already has one.");
		}
		_value = pdfObject;
		pdfObject.Reference = this;
	}

	public PdfReference(PdfObjectID objectID, long position)
	{
		_objectID = objectID;
		_position = position;
	}

	internal void WriteXRefEntry(PdfWriter writer)
	{
		writer.WriteRaw(FormattableString.Invariant($"{_position:0000000000} {_objectID.GenerationNumber:00000} n \n"));
	}

	internal override void WriteObject(PdfWriter writer)
	{
		writer.Write(this);
	}

	internal void SetObject(PdfObject value)
	{
		_value = value;
	}

	public override string ToString()
	{
		return _objectID.ToString() + " R";
	}

	public static void Dereference(ref object item)
	{
		if (item is PdfReference pdfReference)
		{
			item = pdfReference.Value;
		}
	}

	public static void Dereference(ref PdfItem item)
	{
		if (item is PdfReference pdfReference)
		{
			item = pdfReference.Value;
		}
	}
}
