namespace BimContour.Export.Revit.Models.ExportBySchedule;

public enum ModelSendErrorType
{
	TokenInvalid,
	ModelVersionMoreThanCurrentRevit,
	ModelVersionLowerThanCurrentRevit,
	FileOpenedInAnotherRevit,
	FileDoesNotExist,
	Exception
}
