namespace BimContourCore.Domain.Shared.Hashes;

internal interface IConditionHash
{
	string Hash { get; set; }

	string Name { get; set; }

	string Value { get; set; }
}
