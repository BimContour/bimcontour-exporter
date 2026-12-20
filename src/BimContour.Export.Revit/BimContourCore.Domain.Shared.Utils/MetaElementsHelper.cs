namespace BimContourCore.Domain.Shared.Utils;

internal static class MetaElementsHelper
{
	public static int GetFullElemNum(int geomNum, int elNum)
	{
		return (geomNum + 1) * 10000000 + elNum;
	}

	public static int GetGeomIndexFromFullElemNum(int fullElNum)
	{
		return fullElNum / 10000000;
	}
}
