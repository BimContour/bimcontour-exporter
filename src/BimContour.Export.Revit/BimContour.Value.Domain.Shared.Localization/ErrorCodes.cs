namespace BimContour.Value.Domain.Shared.Localization;

internal static class ErrorCodes
{
	public const string CodeNamespace = "BimContourCore.Value.Exceptions";

	public static readonly string CanNotDeleteModelLinkedByApprovedAnalysis = "BimContourCore.Value.Exceptions:CanNotDeleteModelLinkedByApprovedAnalysis";

	public static readonly string CanNotDeleteFolderWithModelLinkedByApprovedAnalysis = "BimContourCore.Value.Exceptions:CanNotDeleteFolderWithModelLinkedByApprovedAnalysis";

	public static readonly string CanNotDeleteUnionModelLinkedByApprovedAnalysis = "BimContourCore.Value.Exceptions:CanNotDeleteUnionModelLinkedByApprovedAnalysis";

	public static readonly string AnalysisNotFound = "BimContourCore.Value.Exceptions:AnalysisNotFound";

	public static readonly string CompareAnalysisNotFound = "BimContourCore.Value.Exceptions:CompareAnalysisNotFound";

	public static readonly string ProjectsNotFound = "BimContourCore.Value.Exceptions:ProjectsNotFound";

	public static readonly string RootNotFound = "BimContourCore.Value.Exceptions:RootNotFound";

	public static readonly string CompanyNotFound = "BimContourCore.Value.Exceptions:CompanyNotFound";

	public static readonly string FormatNameNotFound = "BimContourCore.Value.Exceptions:FormatNameNotFound";

	public static readonly string NonLatinSymbolsInCodes = "BimContourCore.Value.Exceptions:NonLatinSymbolsInCodes";

	public static readonly string ExportTemplateNotFound = "BimContourCore.Value.Exceptions:ExportTemplateNotFound";

	public static readonly string ExportTemplateWithNameAlreadyExist = "BimContourCore.Value.Exceptions:ExportTemplateWithGivenNameAlreadyExist";

	public static readonly string ApprovedAnalysisAlreadyExist = "BimContourCore.Value.Exceptions:ApprovedAnalysisAlreadyExist";

	public static readonly string OnlyCanApproveCompletedAnalysis = "BimContourCore.Value.Exceptions:OnlyCanApproveCompletedAnalysis";

	public static readonly string ImportJobHasErrorAndEmptyLog = "BimContourCore.Value.Exceptions:ImportJobHasErrorAndEmptyLog";

	public static readonly string ImportJobNotCompleted = "BimContourCore.Value.Exceptions:ImportJobNotCompleted";

	public static readonly string ImportJobNotFound = "BimContourCore.Value.Exceptions:ImportJobNotFound";

	public static readonly string NotValidInput = "BimContourCore.Value.Exceptions:NotValidInput";

	public static readonly string SomeInputDataHasEmptyGuid = "BimContourCore.Value.Exceptions:SomeInputDataHasEmptyGuid";

	public static readonly string SomeInputDataGuidsUsedTwice = "BimContourCore.Value.Exceptions:SomeInputDataGuidsUsedTwice";

	public static readonly string SomeInputDeletedDataHasNullGuid = "BimContourCore.Value.Exceptions:SomeInputDeletedDataHasNullGuid";

	public static readonly string SomeInputDeletedDataGuidsAreUsedTwice = "BimContourCore.Value.Exceptions:SomeInputDeletedDataGuidsAreUsedTwice";

	public static readonly string ExportRulesContainDuplicates = "BimContourCore.Value.Exceptions:ExportRulesContainDuplicates";

	public static readonly string ExportRuleWithNameAlreadyExist = "BimContourCore.Value.Exceptions:ExportRuleWithNameAlreadyExist";

	public static readonly string GlobalVariableNotFound = "BimContourCore.Value.Exceptions:GlobalVariableNotFound";

	public static readonly string GlobalVariableWithNameAlreadyExist = "BimContourCore.Value.Exceptions:GlobalVariableWithNameAlreadyExist";

	public static readonly string GlobalVariablesWithNamesAlreadyExist = "BimContourCore.Value.Exceptions:GlobalVariablesWithNamesAlreadyExist";

	public static readonly string PrioritySchemeNotFound = "BimContourCore.Value.Exceptions:PrioritySchemeNotFound";

	public static readonly string PrioritySchemeWithNameAlreadyExist = "BimContourCore.Value.Exceptions:PrioritySchemeWithNameAlreadyExist";

	public static readonly string BindingPatternNotFound = "BimContourCore.Value.Exceptions:BindingPatternNotFound";

	public static readonly string BindingPatternWithNameAlreadyExist = "BimContourCore.Value.Exceptions:BindingPatternWithNameAlreadyExist";

	public static readonly string MeasurementUnitNotFound = "BimContourCore.Value.Exceptions:MeasurementUnitNotFound";

	public static readonly string MeasurementUnitsNotFound = "BimContourCore.Value.Exceptions:MeasurementUnitsNotFound";

	public static readonly string MeasurementUnitsWithNameAlreadyExist = "BimContourCore.Value.Exceptions:MeasurementUnitsWithNameAlreadyExist";

	public static readonly string MeasurementUnitsWithTypeAlreadyExist = "BimContourCore.Value.Exceptions:MeasurementUnitsWithTypeAlreadyExist";

	public static readonly string UnableReadCurrentUserId = "BimContourCore.Value.Exceptions:UnableReadCurrentUserId";

	public static readonly string MetaModelVersionNotFound = "BimContourCore.Value.Exceptions:MetaModelVersionNotFound";

	public static readonly string ProjectNotExistTheUnionModel = "BimContourCore.Value.Exceptions:ProjectNotExistTheUnionModel";

	public static readonly string MetaModelNotFound = "BimContourCore.Value.Exceptions:MetaModelNotFound";

	public static readonly string UnionModelDoesntContainChildren = "BimContourCore.Value.Exceptions:UnionModelDoesntContainChildren";

	public static readonly string TheLastAnalysisInQueueMustBeUnionAnalysis = "BimContourCore.Value.Exceptions:TheLastAnalysisInQueueMustBeUnionAnalysis";

	public static readonly string UnionAnalysisMustBeTheLastAnalysisInQueue = "BimContourCore.Value.Exceptions:UnionAnalysisMustBeTheLastAnalysisInQueue";

	public static readonly string UserHaveNotAccess = "BimContourCore.Value.Exceptions:UserHaveNotAccess";
}
