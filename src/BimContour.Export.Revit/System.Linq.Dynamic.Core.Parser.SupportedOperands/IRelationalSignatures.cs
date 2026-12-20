using System.Diagnostics.CodeAnalysis;

namespace System.Linq.Dynamic.Core.Parser.SupportedOperands;

[_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003EDynamicallyAccessedMembers(_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003EDynamicallyAccessedMemberTypes.All)]
internal interface IRelationalSignatures : IArithmeticSignatures
{
	void F(string x, string y);

	void F(char x, char y);

	void F(DateTime x, DateTime y);

	void F(DateTimeOffset x, DateTimeOffset y);

	void F(TimeSpan x, TimeSpan y);

	void F(char? x, char? y);

	void F(DateTime? x, DateTime? y);

	void F(DateTimeOffset? x, DateTimeOffset? y);

	void F(TimeSpan? x, TimeSpan? y);
}
