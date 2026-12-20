namespace BimContour.Domain.Shared.JsonLocalization;

internal static class ErrorCodes
{
	public const string CodeNamespace = "BimContourCore.Common.Exceptions";

	public static readonly string AnalysisNotFound = "BimContourCore.Common.Exceptions:AnalysisNotFound";

	public static readonly string ProjectsNotFound = "BimContourCore.Common.Exceptions:ProjectsNotFound";

	public static readonly string UserHaveNotAccess = "BimContourCore.Common.Exceptions:UserHaveNotAccess";

	public static readonly string CompanyDoesNotHaveSystemLicense = "BimContourCore.Common.Exceptions:CompanyDoesNotHaveSystemLicense";

	public static readonly string NonLatinSymbolsInCodes = "BimContourCore.Common.Exceptions:NonLatinSymbolsInCodes";

	public static readonly string TagLengthSymbols = "BimContourCore.Common.Exceptions:TagLengthSymbols";

	public static readonly string UnexpectedIdentifier = "BimContourCore.Common.Exceptions:UnexpectedIdentifier";

	public static readonly string ExpressionExpected = "BimContourCore.Common.Exceptions:ExpressionExpected";

	public static readonly string UnbalancedParenthesis = "BimContourCore.Common.Exceptions:UnbalancedParenthesis";

	public static readonly string UnexpectedStringEnding = "BimContourCore.Common.Exceptions:UnexpectedStringEnding";

	public static readonly string UnexpectedDateTimeDelimiter = "BimContourCore.Common.Exceptions:UnexpectedDateTimeDelimiter";

	public static readonly string IdentifierExpected = "BimContourCore.Common.Exceptions:IdentifierExpected";

	public static readonly string SyntaxError = "BimContourCore.Common.Exceptions:SyntaxError";

	public static readonly string FunctionRequiredParameters = "BimContourCore.Common.Exceptions:FunctionRequiredParameters";

	public static readonly string FunctionMaxParameters = "BimContourCore.Common.Exceptions:FunctionMaxParameters";
}
