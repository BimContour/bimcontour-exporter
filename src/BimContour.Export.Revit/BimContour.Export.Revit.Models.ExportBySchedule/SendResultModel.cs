using System;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public class SendResultModel : SendResultItem
{
	public SendResultModel(string path)
	{
		Path = path;
	}

	public SendResultModel()
	{
	}

	internal void SetException(Exception ex)
	{
		ErrorType = ModelSendErrorType.Exception;
		Exception = ex;
		Status = ModelSendStatus.Failed;
	}

	internal void SetError(ModelSendErrorType modelSendErrorType)
	{
		ErrorType = modelSendErrorType;
		Status = ModelSendStatus.Failed;
	}
}
