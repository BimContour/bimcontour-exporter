namespace BimContour.Domain.Shared.Analysis;

internal enum AnalysisResultStatus
{
	New,
	Complete,
	Error,
	Preparing,
	Analyse,
	Gathering,
	Deleted,
	UpdatingChilds
}
