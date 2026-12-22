using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Windows.Forms;
using ONYX.Updater;
using OnyxShared;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyCompany("ONYX")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyFileVersion("1.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]
[assembly: AssemblyProduct("ONYX.Updater")]
[assembly: AssemblyTitle("ONYX.Updater")]
[assembly: AssemblyVersion("1.0.0")]

namespace ONYX.Updater
{
    internal static class Program
    {
        // One updater, three entry points:
        //   --github "<job>" --wait <pid>   live update handoff from ONYX
        //   --recover "<target>" --lang xx  startup repair of an interrupted transaction
        //   --selftest <reportPath>          self-contained engine verification (no install)
        [STAThread]
        private static int Main(string[] args)
        {
            try
            {
                if (args.Length >= 2 && args[0] == "--github")
                {
                    return GitHubApply.Run(args);
                }
                if (args.Length >= 2 && args[0] == "--recover")
                {
                    return GitHubApply.RunRecovery(args);
                }
                if (args.Length >= 2 && args[0] == "--selftest")
                {
                    return GitHubApply.RunSelfTest(args[1]);
                }
                if (args.Length >= 2 && args[0] == "--ui-preview")
                {
                    // Test-only: render the branded dialog without touching any installation.
                    OnyxUi.ShowDialog(args[1] == "info" ? "ONYX Update" : "Update could not be completed",
                        args[1] == "info" ? "ONYX will restart to finish the update." : "The update could not be verified. Open ONYX and check for updates again.",
                        args[1] != "info");
                    return 0;
                }
                OnyxUi.ShowDialog("ONYX Update", "Unsupported update handoff.", true);
                return 2;
            }
            catch (Exception ex)
            {
                try
                {
                    GitHubApply.LogStep("top-level failure: " + ex.GetType().Name + " - " + ex.Message + Environment.NewLine + (ex.StackTrace ?? ""));
                }
                catch
                {
                }
                OnyxUi.ShowDialog("Update could not be completed", "The update could not be verified. Open ONYX and check for updates again.", true);
                return 2;
            }
        }
    }
}
