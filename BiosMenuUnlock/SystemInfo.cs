using System.Management;

namespace BiosMenuUnlock
{
    internal static class SystemInfo
    {
        public static string CpuName() => QueryFirst("Win32_Processor", "Name") ?? "unknown";

        public static string BiosVersion()
        {
            var name = QueryFirst("Win32_BIOS", "Name");
            return name != null ? "v" + name : "unknown";
        }

        private static string QueryFirst(string wmiClass, string property)
        {
            using var cls = new ManagementClass(wmiClass);
            foreach (ManagementObject mo in cls.GetInstances())
                return mo[property]?.ToString();
            return null;
        }
    }
}
