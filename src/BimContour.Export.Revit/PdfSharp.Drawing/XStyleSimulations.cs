using System;

namespace PdfSharp.Drawing;

[Flags]
internal enum XStyleSimulations
{
	None = 0,
	BoldSimulation = 1,
	ItalicSimulation = 2,
	BoldItalicSimulation = BoldSimulation | ItalicSimulation
}
