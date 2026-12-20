using System.Collections.Generic;

namespace BimContour.Export.Domain.Services;

public interface IStorageElement
{
	int ElementsCount { get; set; }

	bool ContainsElement(int id);

	IEnumerable<object> AddElements(IEnumerable<object> els);

	int GetIndexElement(int id);

	int AddElement<T>(int id, T el);

	bool ContainsRef(int id);

	IList<object> GetRefElements();

	void AddRefElement<T>(int id, T el);

	void ClearRefElements();

	void Dispose();
}
