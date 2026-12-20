namespace BimContour.Export.Revit.Services;

public readonly struct InstanceGeomId(int hash, int systemId)
{
	private readonly int _hash = hash;

	private readonly int _systemId = systemId;
}
