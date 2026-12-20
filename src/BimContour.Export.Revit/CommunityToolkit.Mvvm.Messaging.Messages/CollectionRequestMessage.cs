using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.Mvvm.Messaging.Messages;

internal class CollectionRequestMessage<T> : IEnumerable<T>, IEnumerable
{
	private readonly List<T> responses = new List<T>();

	public IReadOnlyCollection<T> Responses => responses;

	public void Reply(T response)
	{
		responses.Add(response);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public IEnumerator<T> GetEnumerator()
	{
		return responses.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
