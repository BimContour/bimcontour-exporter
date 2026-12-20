using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using PdfSharp.Logging;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Advanced;

internal sealed class PdfCrossReferenceTable
{
	private readonly PdfDocument _document;

	public Dictionary<PdfObjectID, PdfReference> ObjectTable = new Dictionary<PdfObjectID, PdfReference>();

	private static int _nestingLevel;

	private Dictionary<PdfItem, object?> _overflow = new Dictionary<PdfItem, object>();

	private PdfDictionary? _deadObject;

	internal bool IsUnderConstruction { get; set; }

	public PdfReference? this[PdfObjectID objectID]
	{
		get
		{
			ObjectTable.TryGetValue(objectID, out PdfReference value);
			return value;
		}
	}

	internal int MaxObjectNumber { get; set; }

	internal PdfObjectID[] AllObjectIDs
	{
		get
		{
			Dictionary<PdfObjectID, PdfReference>.KeyCollection keys = ObjectTable.Keys;
			PdfObjectID[] array = new PdfObjectID[((ICollection)keys).Count];
			((ICollection)keys).CopyTo((Array)array, 0);
			return array;
		}
	}

	internal PdfReference[] AllReferences
	{
		get
		{
			Dictionary<PdfObjectID, PdfReference>.ValueCollection values = ObjectTable.Values;
			List<PdfReference> list = new List<PdfReference>(values);
			list.Sort(PdfReference.Comparer);
			PdfReference[] array = new PdfReference[values.Count];
			list.CopyTo(array, 0);
			return array;
		}
	}

	public PdfReference DeadObject
	{
		get
		{
			if (_deadObject == null)
			{
				_deadObject = new PdfDictionary(_document);
				Add(_deadObject);
				_deadObject.Elements.Add("/DeadObjectCount", new PdfInteger());
			}
			return _deadObject.ReferenceNotNull;
		}
	}

	public PdfCrossReferenceTable(PdfDocument document)
	{
		_document = document;
	}

	public void Add(PdfReference iref)
	{
		if (iref.ObjectID.IsEmpty)
		{
			iref.ObjectID = new PdfObjectID(GetNewObjectNumber());
		}
		if (ObjectTable.ContainsKey(iref.ObjectID))
		{
			PdfSharpLogHost.PdfReadingLogger.LogError("Object '{ObjectID}' already exists in xref table. The latter one is used.", iref.ObjectID);
			ObjectTable.Remove(iref.ObjectID);
		}
		ObjectTable.Add(iref.ObjectID, iref);
	}

	public void Add(PdfObject value)
	{
		if (value.Owner == null)
		{
			value.Document = _document;
		}
		if (value.ObjectID.IsEmpty)
		{
			value.SetObjectID(GetNewObjectNumber(), 0);
		}
		if (ObjectTable.ContainsKey(value.ObjectID))
		{
			throw new InvalidOperationException("Object already in table.");
		}
		ObjectTable.Add(value.ObjectID, value.ReferenceNotNull);
	}

	public bool TryAdd(PdfObject value)
	{
		if (value.ObjectID.IsEmpty || !ObjectTable.ContainsKey(value.ObjectID))
		{
			Add(value);
			return true;
		}
		return false;
	}

	public void Remove(PdfReference iref)
	{
		ObjectTable.Remove(iref.ObjectID);
	}

	public bool Contains(PdfObjectID objectID)
	{
		return ObjectTable.ContainsKey(objectID);
	}

	public int GetNewObjectNumber()
	{
		return ++MaxObjectNumber;
	}

	internal void WriteObject(PdfWriter writer)
	{
		writer.WriteRaw("xref\n");
		PdfReference[] allReferences = AllReferences;
		int num = allReferences.Length;
		writer.WriteRaw(FormattableString.Invariant($"0 {num + 1}\n"));
		writer.WriteRaw(FormattableString.Invariant($"{0:0000000000} {65535:00000} f \n"));
		for (int i = 0; i < num; i++)
		{
			PdfReference pdfReference = allReferences[i];
			writer.WriteRaw(FormattableString.Invariant($"{pdfReference.Position:0000000000} {pdfReference.GenerationNumber:00000} n \n"));
		}
	}

	internal void HandleOrphanedReferences()
	{
	}

	internal int Compact()
	{
		int count = ObjectTable.Count;
		PdfReference[] array = TransitiveClosure(_document.Trailer);
		MaxObjectNumber = 0;
		ObjectTable.Clear();
		PdfReference[] array2 = array;
		foreach (PdfReference pdfReference in array2)
		{
			if (!ObjectTable.ContainsKey(pdfReference.ObjectID))
			{
				ObjectTable.Add(pdfReference.ObjectID, pdfReference);
				MaxObjectNumber = Math.Max(MaxObjectNumber, pdfReference.ObjectNumber);
			}
		}
		return count - ObjectTable.Count;
	}

	internal void Renumber()
	{
		PdfReference[] allReferences = AllReferences;
		ObjectTable.Clear();
		int num = allReferences.Length;
		for (int i = 0; i < num; i++)
		{
			PdfReference pdfReference = allReferences[i];
			pdfReference.ObjectID = new PdfObjectID(i + 1);
			ObjectTable.Add(pdfReference.ObjectID, pdfReference);
		}
		MaxObjectNumber = num;
	}

	internal long GetPositionOfObjectBehind(PdfObject obj, long position)
	{
		long num = long.MaxValue;
		PdfReference pdfReference = null;
		foreach (PdfReference value in ObjectTable.Values)
		{
			long position2 = value.Position;
			if (position2 >= position && position2 < num && value != obj.Reference)
			{
				num = position2;
				pdfReference = value;
			}
		}
		return pdfReference?.Position ?? (-1);
	}

	[Conditional("DEBUG_")]
	public void CheckConsistence()
	{
		Dictionary<PdfReference, object> dictionary = new Dictionary<PdfReference, object>();
		foreach (PdfReference value in ObjectTable.Values)
		{
			dictionary.Add(value, null);
		}
		Dictionary<PdfObjectID, object> dictionary2 = new Dictionary<PdfObjectID, object>();
		foreach (PdfReference value2 in ObjectTable.Values)
		{
			dictionary2.Add(value2.ObjectID, null);
		}
		Dictionary<PdfObjectID, PdfReference>.ValueCollection values = ObjectTable.Values;
		PdfReference[] array = new PdfReference[((ICollection)values).Count];
		((ICollection)values).CopyTo((Array)array, 0);
	}

	public PdfReference[] TransitiveClosure(PdfObject pdfObject, int depth = 32767)
	{
		Dictionary<PdfItem, object> dictionary = new Dictionary<PdfItem, object>();
		_overflow = new Dictionary<PdfItem, object>();
		TransitiveClosureImplementation(dictionary, pdfObject);
		while (_overflow.Count > 0)
		{
			PdfObject[] array = new PdfObject[_overflow.Count];
			Dictionary<PdfItem, object?>.KeyCollection keys = _overflow.Keys;
			PdfItem[] array2 = array;
			keys.CopyTo(array2, 0);
			_overflow = new Dictionary<PdfItem, object>();
			foreach (PdfObject pdfObject2 in array)
			{
				TransitiveClosureImplementation(dictionary, pdfObject2);
			}
		}
		Dictionary<PdfItem, object>.KeyCollection keys2 = dictionary.Keys;
		PdfReference[] array3 = new PdfReference[((ICollection)keys2).Count];
		((ICollection)keys2).CopyTo((Array)array3, 0);
		return array3;
	}

	private void TransitiveClosureImplementation(Dictionary<PdfItem, object?> objects, PdfObject pdfObject)
	{
		try
		{
			_nestingLevel++;
			if (_nestingLevel >= 1000)
			{
				if (!_overflow.ContainsKey(pdfObject))
				{
					_overflow.Add(pdfObject, null);
				}
				return;
			}
			IEnumerable enumerable = null;
			if (pdfObject is PdfDictionary pdfDictionary)
			{
				enumerable = pdfDictionary.Elements.Values;
			}
			else if (pdfObject is PdfArray pdfArray)
			{
				enumerable = pdfArray.Elements;
			}
			if (enumerable == null)
			{
				return;
			}
			foreach (PdfItem item in enumerable)
			{
				PdfReference pdfReference = item as PdfReference;
				if (pdfReference != null)
				{
					if (pdfReference.Document != _document)
					{
						PdfSharpLogHost.PdfReadingLogger.LogError("Bad iref: " + pdfReference.ObjectID);
					}
					if (objects.ContainsKey(pdfReference))
					{
						continue;
					}
					PdfObject value = pdfReference.Value;
					if (pdfReference.Document != null)
					{
						if (value == null)
						{
							pdfReference = ObjectTable[pdfReference.ObjectID];
							value = pdfReference.Value;
						}
						objects.Add(pdfReference, null);
						if (value is PdfArray || value is PdfDictionary)
						{
							TransitiveClosureImplementation(objects, value);
						}
					}
				}
				else
				{
					PdfObject pdfObject2 = item as PdfObject;
					if ((pdfObject2 != null && (pdfObject2 is PdfDictionary || pdfObject2 is PdfArray)) ? true : false)
					{
						TransitiveClosureImplementation(objects, pdfObject2);
					}
				}
			}
		}
		finally
		{
			_nestingLevel--;
		}
	}
}
