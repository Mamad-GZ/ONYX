using System;
using System.Threading.Tasks;

namespace ONYX.App.Services;

public sealed class TelegramCommandSpec
{
	public string Name { get; init; } = string.Empty;


	public string Summary { get; init; } = string.Empty;


	public string Usage { get; init; } = string.Empty;



	public bool Sensitive { get; init; }

	public Func<string[], Task<string>> Handler { get; init; } = (string[] _003Cp0_003E) => Task.FromResult(string.Empty);

}
