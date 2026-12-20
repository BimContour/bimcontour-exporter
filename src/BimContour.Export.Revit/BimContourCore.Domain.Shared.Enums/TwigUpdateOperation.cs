namespace BimContourCore.Domain.Shared.Enums;

internal enum TwigUpdateOperation
{
	None,
	ChangeProperty,
	ChangeMany,
	Replace,
	Delete,
	Create,
	BlockMany
}
