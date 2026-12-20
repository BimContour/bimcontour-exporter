using System.Text;

namespace BimContour.Export.Domain.Services;

public class StoredItem
{
	public int Index { get; private set; }

	public object Item { get; private set; }

	public string CashedJson { get; set; }

	public StringBuilder Sb { get; set; }

	public StoredItem(int index, object item, StringBuilder sb = null)
	{
		Index = index;
		Item = item;
		Sb = sb;
	}
}
