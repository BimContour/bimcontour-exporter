using System;
using System.Collections.Generic;

namespace BimContour.Domain.Shared.Analysis;

internal interface IAnalysisResult
{
	Guid Id { get; }

	string Name { get; set; }

	AnalysisResultStatus Status { get; set; }

	int Version { get; set; }

	DateTime Date { get; set; }

	DateTime DateModel { get; set; }

	int Progress { get; set; }

	string Error { get; set; }

	Guid ProjId { get; set; }

	Guid ModelId { get; set; }

	Guid MetaModelId { get; set; }

	Guid MetaModelVersionId { get; set; }

	int MetaModelVersionIndex { get; set; }

	Guid[] Meta { get; set; }

	Guid[] Glb { get; set; }

	Guid[] GeomData { get; set; }

	string Desc { get; set; }

	bool IsTest { get; set; }

	string ConcurrencyStamp { get; set; }

	Guid ExportXlsxId { get; set; }

	List<Guid> ChildAnalyzes { get; set; }
}
