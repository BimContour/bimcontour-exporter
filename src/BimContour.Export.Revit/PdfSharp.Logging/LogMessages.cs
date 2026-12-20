using System;
using System.CodeDom.Compiler;
using Microsoft.Extensions.Logging;

namespace PdfSharp.Logging;

internal static class LogMessages
{
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string?, Exception?> __PdfDocumentCreatedCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(50000, "Document creation"), "New PDF document '{DocumentName}' created.", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string?, Exception?> __PdfDocumentSavedCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(50000, "Document creation"), "PDF document '{documentName}' saved.", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string?, Exception?> __NewPdfPageAddedCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(50001, "Page creation"), "New PDF page added to document '{documentName}'.", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string?, Exception?> __ExistingPdfPageAddedCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(50001, "Page creation"), "Existing PDF page added to document '{documentName}'.", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	private static readonly Action<ILogger, string?, Exception?> __XGraphicsCreatedCallback = LoggerMessage.Define<string>(LogLevel.Information, new EventId(50002, "Graphics creation"), "New XGraphics created from '{source}'.", new LogDefineOptions
	{
		SkipEnabledCheck = true
	});

	[LoggerMessage(Level = LogLevel.Information, EventId = 50000, EventName = "Document creation", Message = "New PDF document '{DocumentName}' created.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void PdfDocumentCreated(this ILogger logger, string? documentName)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__PdfDocumentCreatedCallback(logger, documentName, null);
		}
	}

	[LoggerMessage(Level = LogLevel.Information, EventId = 50000, EventName = "Document creation", Message = "PDF document '{documentName}' saved.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void PdfDocumentSaved(this ILogger logger, string? documentName)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__PdfDocumentSavedCallback(logger, documentName, null);
		}
	}

	[LoggerMessage(Level = LogLevel.Information, EventId = 50001, EventName = "Page creation", Message = "New PDF page added to document '{documentName}'.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void NewPdfPageAdded(this ILogger logger, string? documentName)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__NewPdfPageAddedCallback(logger, documentName, null);
		}
	}

	[LoggerMessage(Level = LogLevel.Information, EventId = 50001, EventName = "Page creation", Message = "Existing PDF page added to document '{documentName}'.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void ExistingPdfPageAdded(this ILogger logger, string? documentName)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__ExistingPdfPageAddedCallback(logger, documentName, null);
		}
	}

	[LoggerMessage(Level = LogLevel.Information, EventId = 50002, EventName = "Graphics creation", Message = "New XGraphics created from '{source}'.")]
	[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
	public static void XGraphicsCreated(this ILogger logger, string? source)
	{
		if (logger.IsEnabled(LogLevel.Information))
		{
			__XGraphicsCreatedCallback(logger, source, null);
		}
	}
}
