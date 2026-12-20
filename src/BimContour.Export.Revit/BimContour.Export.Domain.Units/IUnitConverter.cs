namespace BimContour.Export.Domain.Units;

public interface IUnitConverter
{
	double ConvertFromInternalUnits(object parameter);

	double ConvertFromInternalUnits(double value, BimContourExportDisplayUnitType unitType);

	double ConvertToInternalUnits(double value, BimContourExportDisplayUnitType unitType);

	bool CheckUnitType(object definition, BimContourExportUnitType unitType);
}
