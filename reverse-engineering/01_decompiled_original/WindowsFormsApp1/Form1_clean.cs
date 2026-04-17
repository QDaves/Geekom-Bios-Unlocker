using System;
using System.Diagnostics;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Sunisoft.IrisSkin;

namespace WindowsFormsApp1
{
    public class Form1 : Form
    {
        private static bool m_bX64;
        private readonly SkinEngine skin = new SkinEngine();

        [DllImport("inpout32.dll")] private static extern uint IsInpOutDriverOpen();
        [DllImport("inpout32.dll")] private static extern void Out32(uint PortAddress, uint Data);
        [DllImport("inpout32.dll")] private static extern uint Inp32(uint PortAddress);

        [DllImport("inpoutx64.dll", EntryPoint = "IsInpOutDriverOpen")]
        private static extern uint IsInpOutDriverOpen_x64();
        [DllImport("inpoutx64.dll", EntryPoint = "Out32")]
        private static extern void Out32_x64(uint PortAddress, uint Data);
        [DllImport("inpoutx64.dll", EntryPoint = "Inp32")]
        private static extern uint Inp32_x64(uint PortAddress);

        public Form1()
        {
            InitializeComponent();
            skin.SkinStream = Assembly.GetEntryAssembly()
                .GetManifestResourceStream("WindowsFormsApp1.libs.DeepCyan.ssk");
            skin.SkinAllForm = true;
            skin.Active = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label_CpuInfoShow.Text = GetCpuID();
            label_BiosVerShow.Text = GetBiosID();
        }

        public static void Delay(int milliSecond)
        {
            int start = Environment.TickCount;
            while (Math.Abs(Environment.TickCount - start) < milliSecond)
                Thread.Sleep(5);
        }

        public string GetCpuInformation()
        {
            string result = string.Empty;
            var q = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS");
            foreach (ManagementObject it in q.Get())
                result = it["Name"].ToString();
            return result;
        }

        public string GetCpuID()
        {
            var cls = new ManagementClass("Win32_Processor");
            foreach (ManagementObject mo in cls.GetInstances())
                return mo.Properties["Name"].Value.ToString();
            return null;
        }

        public string GetBiosID()
        {
            var cls = new ManagementClass("Win32_BIOS");
            foreach (ManagementObject mo in cls.GetInstances())
                return "v" + mo.Properties["Name"].Value.ToString();
            return null;
        }

        private void button_Restart_Click(object sender, EventArgs e) => Restart();

        public void Exec(string cmd)
        {
            try
            {
                using var p = new Process();
                p.StartInfo.FileName               = "cmd.exe";
                p.StartInfo.UseShellExecute        = false;
                p.StartInfo.RedirectStandardInput  = true;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.RedirectStandardError  = true;
                p.StartInfo.CreateNoWindow         = true;
                p.Start();
                p.StandardInput.WriteLine(cmd + "&exit");
                p.StandardInput.AutoFlush = true;
                p.WaitForExit();
            }
            catch { }
        }

        public void Restart() => Exec("shutdown -r -f -t 0");

        private void button_ShowBiosMenu_Click(object sender, EventArgs e)
        {
            Out32(0x72, 0x20);
            Delay(5);
            Out32(0x73, 0xAA);

            MessageBox.Show("BIOS hidden menu is open, please restart!");
            button_ShowBiosMenu.Text = "The menu has been opened";
        }
    }
}
