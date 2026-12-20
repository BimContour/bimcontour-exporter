using System;
using System.Diagnostics;
using System.Linq;

namespace PdfSharp.Pdf.Content.Objects;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DebuggerTypeProxy(typeof(COperatorDebuggerDisplay))]
internal class COperator : CObject
{
	internal class COperatorDebuggerDisplay(COperator o)
	{
		public string Name => o.Name + " - " + o.OpCode.Description;

		public string Postscript => o.OpCode.Postscript ?? "<none>";

		public OpCodeFlags Flags => o.OpCode.Flags;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public CObject[] Operands => o.Operands.ToArray();
	}

	private CSequence? _sequence;

	private readonly OpCode _opCode;

	public virtual string Name => _opCode.Name;

	public CSequence Operands => _sequence ?? (_sequence = new CSequence());

	public OpCode OpCode => _opCode;

	public static Func<COperator, string> debuggerDisplay { get; set; } = (COperator o) => o.ToString(15);

	private string DebuggerDisplay => debuggerDisplay(this);

	protected COperator()
	{
		_opCode = null;
	}

	internal COperator(OpCode opcode)
	{
		_opCode = opcode;
	}

	public new COperator Clone()
	{
		return (COperator)Copy();
	}

	public override string ToString()
	{
		if (_opCode.OpCodeName == OpCodeName.Dictionary)
		{
			return " ";
		}
		return Name;
	}

	internal override void WriteObject(ContentWriter writer)
	{
		if (_sequence != null)
		{
			int count = _sequence.Count;
			for (int i = 0; i < count; i++)
			{
				_sequence[i].WriteObject(writer);
			}
		}
		writer.WriteLineRaw((_opCode.OpCodeName == OpCodeName.Dictionary) ? " " : Name);
	}

	public string ToString(int maxOperandsStringLength)
	{
		if (maxOperandsStringLength < 1)
		{
			return ToString();
		}
		string text = "";
		foreach (CObject operand in Operands)
		{
			string text2 = operand?.ToString() + ", ";
			text += text2;
			if (text.Length > maxOperandsStringLength + ", ".Length)
			{
				text = Operands.Count + " operands, ";
				break;
			}
		}
		if (text.Length > 0)
		{
			text = text.Substring(0, text.Length - ", ".Length);
		}
		return $"{Name,-4}({text})  # {OpCode.Description}";
	}
}
