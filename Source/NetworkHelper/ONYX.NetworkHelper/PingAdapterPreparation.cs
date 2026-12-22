using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ONYX.NetworkHelper;

internal sealed class PingAdapterPreparation(IPingAdapterSetup setup)
{
	private bool _driverStaged;

	public async Task<string> CreateAsync(CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		await setup.CleanupAsync().ConfigureAwait(continueOnCapturedContext: false);
		token.ThrowIfCancellationRequested();
		if (!_driverStaged)
		{
			await setup.StageDriverAsync().ConfigureAwait(continueOnCapturedContext: false);
			_driverStaged = true;
		}
		token.ThrowIfCancellationRequested();
		string name = "ONYX-Ping-" + Guid.NewGuid().ToString("N");
		setup.Record(name);
		try
		{
			await setup.CreateAsync(name).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			_driverStaged = false;
			throw;
		}
		token.ThrowIfCancellationRequested();
		for (int i = 0; i < 20; i++)
		{
			string text = setup.Find(name);
			if (text != null)
			{
				return text;
			}
			await Task.Delay(250, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		_driverStaged = false;
		throw new IOException("adapter_not_ready");
	}
}
