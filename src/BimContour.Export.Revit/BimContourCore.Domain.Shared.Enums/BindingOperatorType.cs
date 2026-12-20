using System.ComponentModel;

namespace BimContourCore.Domain.Shared.Enums;

internal enum BindingOperatorType
{
	[Description("=")]
	EqualOp,
	GreaterOp,
	LessOp,
	ContainsOp,
	StartsOp,
	EndsOp,
	RangeOp,
	Value,
	TrueValue,
	FalseValue
}
