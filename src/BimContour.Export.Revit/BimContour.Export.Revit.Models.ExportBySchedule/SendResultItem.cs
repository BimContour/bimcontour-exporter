using System;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public abstract class SendResultItem
{
	public string Path { get; set; }

	[JsonIgnore]
	public ModelSendStatus Status { get; set; }

	[JsonIgnore]
	public ModelSendErrorType? ErrorType { get; set; }

	public string StatusText => Status switch
	{
		ModelSendStatus.Sent => "Отправлено", 
		ModelSendStatus.Unchanged => "Не изменено, отправка не требуется", 
		ModelSendStatus.Failed => "Ошибка при отправке", 
		ModelSendStatus.CancelByUser => "Отменено пользователем", 
		_ => "Неизвестный статус", 
	};

	public string ErrorText => ErrorType switch
	{
		ModelSendErrorType.TokenInvalid => "Неверный или истёкший токен", 
		ModelSendErrorType.ModelVersionMoreThanCurrentRevit => "Версия модели выше текущей версии Revit", 
		ModelSendErrorType.ModelVersionLowerThanCurrentRevit => "Версия модели ниже текущей версии Revit", 
		ModelSendErrorType.FileOpenedInAnotherRevit => "Файл открыт в другом экземпляре Revit", 
		ModelSendErrorType.FileDoesNotExist => "Файл не существует", 
		ModelSendErrorType.Exception => "Непредвиденная ошибка", 
		_ => null, 
	};

	public Exception Exception { get; set; }

	public override string ToString()
	{
		string text = "Путь: " + Path + ", Статус: " + StatusText;
		string empty = string.Empty;
		if (Exception != null)
		{
			empty = ", Исключение: " + Exception.Message + " " + Exception.StackTrace;
		}
		else
		{
			empty = (string.IsNullOrWhiteSpace(ErrorText) ? "" : (", Ошибка: " + ErrorText));
		}
		return text + empty;
	}
}
