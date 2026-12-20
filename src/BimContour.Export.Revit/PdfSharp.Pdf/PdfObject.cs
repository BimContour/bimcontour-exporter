using System;
using System.Diagnostics;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf;

internal abstract class PdfObject : PdfItem
{
	internal PdfDocument _document;

	private PdfObjectInternals? _internals;

	private PdfReference? _iref;

	public virtual PdfDocument Owner => _document;

	internal virtual PdfDocument Document
	{
		set
		{
			if (_document != value)
			{
				if (_document != null)
				{
					throw new InvalidOperationException("Cannot change document if it was set.");
				}
				_document = value;
				if (_iref != null)
				{
					_iref.Document = value;
				}
			}
		}
	}

	public string Comment { get; set; } = "";

	public bool IsIndirect => _iref != null;

	public PdfObjectInternals Internals => _internals ?? (_internals = new PdfObjectInternals(this));

	internal PdfObjectID ObjectID => _iref?.ObjectID ?? PdfObjectID.Empty;

	internal int ObjectNumber => ObjectID.ObjectNumber;

	internal int GenerationNumber => ObjectID.GenerationNumber;

	public PdfReference? Reference
	{
		get
		{
			return _iref;
		}
		internal set
		{
			_iref = value;
		}
	}

	public PdfReference ReferenceNotNull => _iref ?? throw new InvalidOperationException("The indirect reference must be not null here.");

	protected PdfObject()
	{
	}

	protected PdfObject(PdfDocument document)
	{
		Document = document;
	}

	protected PdfObject(PdfObject obj)
		: this(obj.Owner)
	{
		if (obj._iref != null)
		{
			obj._iref.Value = this;
		}
	}

	public new PdfObject Clone()
	{
		return (PdfObject)Copy();
	}

	protected override object Copy()
	{
		PdfObject pdfObject = (PdfObject)base.Copy();
		pdfObject._document = null;
		pdfObject._iref = null;
		return pdfObject;
	}

	internal void SetObjectID(int objectNumber, int generationNumber)
	{
		PdfObjectID objectID = new PdfObjectID(objectNumber, generationNumber);
		if (_iref == null)
		{
			_iref = _document.IrefTable[objectID];
		}
		if (_iref == null)
		{
			new PdfReference(this);
			_iref.ObjectID = objectID;
		}
		_iref.Value = this;
		_iref.Document = _document;
	}

	internal virtual void PrepareForSave()
	{
	}

	internal override void WriteObject(PdfWriter writer)
	{
	}

	internal static PdfObject DeepCopyClosure(PdfDocument owner, PdfObject externalObject)
	{
		PdfObject[] closure = externalObject.Owner.Internals.GetClosure(externalObject);
		int num = closure.Length;
		PdfImportedObjectTable pdfImportedObjectTable = new PdfImportedObjectTable(owner, externalObject.Owner);
		for (int i = 0; i < num; i++)
		{
			PdfObject pdfObject = closure[i];
			PdfObject pdfObject2 = pdfObject.Clone();
			pdfObject2.Document = owner;
			if (pdfObject.Reference != null)
			{
				owner.IrefTable.Add(pdfObject2);
				pdfImportedObjectTable.Add(pdfObject.ObjectID, pdfObject2.Reference);
			}
			closure[i] = pdfObject2;
		}
		for (int j = 0; j < num; j++)
		{
			PdfObject value = closure[j];
			FixUpObject(pdfImportedObjectTable, owner, value);
		}
		return closure[0];
	}

	internal static PdfObject ImportClosure(PdfImportedObjectTable importedObjectTable, PdfDocument owner, PdfObject externalObject)
	{
		PdfObject[] closure = externalObject.Owner.Internals.GetClosure(externalObject);
		int num = closure.Length;
		for (int i = 0; i < num; i++)
		{
			PdfObject pdfObject = closure[i];
			if (importedObjectTable.Contains(pdfObject.ObjectID))
			{
				PdfReference pdfReference = importedObjectTable[pdfObject.ObjectID];
				closure[i] = pdfReference.Value;
				continue;
			}
			PdfObject pdfObject2 = pdfObject.Clone();
			pdfObject2.Document = owner;
			if (pdfObject.Reference != null)
			{
				owner.IrefTable.Add(pdfObject2);
				importedObjectTable.Add(pdfObject.ObjectID, pdfObject2.Reference);
			}
			closure[i] = pdfObject2;
		}
		for (int j = 0; j < num; j++)
		{
			PdfObject value = closure[j];
			FixUpObject(importedObjectTable, importedObjectTable.Owner, value);
		}
		return closure[0];
	}

	private static void FixUpObject(PdfImportedObjectTable iot, PdfDocument owner, PdfObject value)
	{
		if (value is PdfDictionary pdfDictionary)
		{
			if (pdfDictionary.Owner == null)
			{
				pdfDictionary.Document = owner;
			}
			PdfName[] keyNames = pdfDictionary.Elements.KeyNames;
			foreach (PdfName key in keyNames)
			{
				PdfItem pdfItem = pdfDictionary.Elements[key];
				if (pdfItem is PdfReference pdfReference)
				{
					if (pdfReference.Document != owner)
					{
						PdfReference value2 = iot[pdfReference.ObjectID];
						pdfDictionary.Elements[key] = value2;
					}
				}
				else if (pdfItem is PdfObject value3)
				{
					FixUpObject(iot, owner, value3);
				}
			}
		}
		else if (value is PdfArray pdfArray)
		{
			if (pdfArray.Owner == null)
			{
				pdfArray.Document = owner;
			}
			int count = pdfArray.Elements.Count;
			for (int j = 0; j < count; j++)
			{
				PdfItem pdfItem2 = pdfArray.Elements[j];
				if (pdfItem2 is PdfReference pdfReference2)
				{
					if (pdfReference2.Document != owner)
					{
						PdfReference value4 = iot[pdfReference2.ObjectID];
						pdfArray.Elements[j] = value4;
					}
				}
				else if (pdfItem2 is PdfObject value5)
				{
					FixUpObject(iot, owner, value5);
				}
			}
		}
		else if (value is PdfNameObject || value is PdfStringObject || value is PdfBooleanObject || value is PdfNumberObject)
		{
			bool flag = true;
		}
		else
		{
			bool flag = false;
		}
	}

	[Conditional("DEBUG")]
	private static void DebugCheckNonObjects(PdfItem item)
	{
		if (!(item is PdfName) && !(item is PdfBoolean) && !(item is PdfNumber) && !(item is PdfString) && !(item is PdfRectangle))
		{
			_ = item is PdfNull;
		}
	}
}
