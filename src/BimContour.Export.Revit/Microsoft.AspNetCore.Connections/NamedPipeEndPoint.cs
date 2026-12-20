using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace Microsoft.AspNetCore.Connections;

internal sealed class NamedPipeEndPoint : EndPoint
{
	internal const string LocalComputerServerName = ".";

	public string ServerName { get; }

	public string PipeName { get; }

	public NamedPipeEndPoint(string pipeName)
		: this(pipeName, ".")
	{
	}

	public NamedPipeEndPoint(string pipeName, string serverName)
	{
		ServerName = serverName;
		PipeName = pipeName;
	}

	public override string ToString()
	{
		return "\\\\" + ServerName + "\\pipe\\" + PipeName;
	}

	public override bool Equals([_003Cca905a93_002Df6b4_002D42c2_002D9f86_002D0d68ec984b6b_003ENotNullWhen(true)] object? obj)
	{
		if (obj is NamedPipeEndPoint namedPipeEndPoint && namedPipeEndPoint.ServerName == ServerName)
		{
			return namedPipeEndPoint.PipeName == PipeName;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ServerName.GetHashCode() ^ PipeName.GetHashCode();
	}
}
