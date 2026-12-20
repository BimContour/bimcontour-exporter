namespace System.Runtime.CompilerServices;

internal static class _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERuntimeHelpers
{
	public static T[] GetSubArray<T>(T[] array, _003C060d67eb_002D6b7c_002D4452_002D9a56_002D937aa72bb541_003ERange range)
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
