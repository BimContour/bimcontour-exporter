using System;
using System.Collections.Generic;
using System.Linq;
using PdfSharp.Pdf.Structure;

namespace PdfSharp.UniversalAccessibility;

internal class StructureStack
{
	private readonly UAManager _uaManager;

	private readonly List<StructureItem> _list = new List<StructureItem>();

	public PdfStructureElement MostInnerStructureElement
	{
		get
		{
			for (int num = _list.Count - 1; num >= 0; num--)
			{
				if (_list[num] is StructureElementItem structureElementItem)
				{
					return structureElementItem.Element;
				}
			}
			return _uaManager.StructureTreeElementDocument;
		}
	}

	public StructureItem? Current
	{
		get
		{
			int count = _list.Count;
			if (count == 0)
			{
				return null;
			}
			return _list[count - 1];
		}
	}

	public IEnumerable<StructureItem> Items => _list.AsEnumerable();

	public StructureStack(UAManager uaManager)
	{
		_uaManager = uaManager;
	}

	public void Push(StructureItem item)
	{
		item.StructureBuilder = _uaManager.StructureBuilder;
		_list.Add(item);
	}

	public StructureItem Pop()
	{
		int num = _list.Count - 1;
		if (num < 0)
		{
			throw new InvalidOperationException("Pop on empty stack.");
		}
		StructureItem result = _list[num];
		_list.RemoveAt(num);
		return result;
	}
}
