namespace System.Runtime.CompilerServices;

internal static class _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERuntimeHelpers
{
	public static T[] GetSubArray<T>(T[] array, _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange range)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		var (sourceIndex, num) = range.GetOffsetAndLength(array.Length);
		if (default(T) != null || typeof(T[]) == array.GetType())
		{
			if (num == 0)
			{
				return Array.Empty<T>();
			}
			T[] array2 = new T[num];
			Array.Copy(array, sourceIndex, array2, 0, num);
			return array2;
		}
		T[] array3 = (T[])Array.CreateInstance(array.GetType().GetElementType(), num);
		Array.Copy(array, sourceIndex, array3, 0, num);
		return array3;
	}
}
