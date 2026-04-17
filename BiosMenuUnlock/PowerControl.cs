using System.Diagnostics;

namespace BiosMenuUnlock
{
    internal static class PowerControl
    {
        public static void Reboot()
        {
            var psi = new ProcessStartInfo("shutdown.exe", "-r -f -t 0")
            {
                CreateNoWindow  = true,
                UseShellExecute = false,
                WindowStyle     = ProcessWindowStyle.Hidden,
            };
            using var p = Process.Start(psi);
            p?.WaitForExit();
        }
    }
}
