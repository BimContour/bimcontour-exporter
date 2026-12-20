using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using Volo.Abp.Logging;

namespace Volo.Abp.Validation;

internal class AbpValidationException : AbpException, IHasLogLevel, IHasValidationErrors, IExceptionWithSelfLogging
{
	public IList<ValidationResult> ValidationErrors { get; }

	public LogLevel LogLevel { get; set; }

	public AbpValidationException()
	{
		ValidationErrors = new List<ValidationResult>();
		LogLevel = LogLevel.Warning;
	}

	public AbpValidationException(string message)
		: base(message)
	{
		ValidationErrors = new List<ValidationResult>();
		LogLevel = LogLevel.Warning;
	}

	public AbpValidationException(IList<ValidationResult> validationErrors)
	{
		ValidationErrors = validationErrors;
		LogLevel = LogLevel.Warning;
	}

	public AbpValidationException(string message, IList<ValidationResult> validationErrors)
		: base(message)
	{
		ValidationErrors = validationErrors;
		LogLevel = LogLevel.Warning;
	}

	public AbpValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
		ValidationErrors = new List<ValidationResult>();
		LogLevel = LogLevel.Warning;
	}

	public void Log(ILogger logger)
	{
		if (ValidationErrors.IsNullOrEmpty())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("There are " + ValidationErrors.Count + " validation errors:");
		foreach (ValidationResult validationError in ValidationErrors)
		{
			string text = "";
			if (validationError.MemberNames != null && validationError.MemberNames.Any())
			{
				text = " (" + string.Join(", ", validationError.MemberNames) + ")";
			}
			stringBuilder.AppendLine(validationError.ErrorMessage + text);
		}
		logger.LogWithLevel(LogLevel, stringBuilder.ToString());
	}
}
