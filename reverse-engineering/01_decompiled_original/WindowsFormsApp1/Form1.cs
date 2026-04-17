using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Sunisoft.IrisSkin;

namespace WindowsFormsApp1;

public class Form1 : Form
{
	private static bool m_bX64;

	private SkinEngine skin = new SkinEngine();

	private IContainer components = null;

	private Label label_BiosVer;

	private Label label_BiosVerShow;

	private Button button_ShowBiosMenu;

	private Button button_Restart;

	private Label label_CpuInfo;

	private Label label_CpuInfoShow;

	[DllImport("inpout32.dll")]
	private static extern uint IsInpOutDriverOpen();

	[DllImport("inpout32.dll")]
	private static extern void Out32(uint PortAddress, uint Data);

	[DllImport("inpout32.dll")]
	private static extern uint Inp32(uint PortAddress);

	[DllImport("inpoutx64.dll", EntryPoint = "IsInpOutDriverOpen")]
	private static extern uint IsInpOutDriverOpen_x64();

	[DllImport("inpoutx64.dll", EntryPoint = "Out32")]
	private static extern void Out32_x64(uint PortAddress, uint Data);

	[DllImport("inpoutx64.dll", EntryPoint = "Inp32")]
	private static extern uint Inp32_x64(uint PortAddress);

	public Form1()
	{
		InitializeComponent();
		skin.SkinStream = Assembly.GetEntryAssembly().GetManifestResourceStream("WindowsFormsApp1.libs.DeepCyan.ssk");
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
		int tickCount = Environment.TickCount;
		while (Math.Abs(Environment.TickCount - tickCount) < milliSecond)
		{
			Thread.Sleep(5);
		}
	}

	public string GetCpuInformation()
	{
		string result = string.Empty;
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS");
		foreach (ManagementObject item in managementObjectSearcher.Get())
		{
			result = item["Name"].ToString();
		}
		return result;
	}

	public string GetCpuID()
	{
		string result = null;
		ManagementClass managementClass = new ManagementClass("Win32_Processor");
		ManagementObjectCollection instances = managementClass.GetInstances();
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = instances.GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
				result = managementObject.Properties["Name"].Value.ToString();
			}
		}
		return result;
	}

	public string GetBiosID()
	{
		string result = null;
		ManagementClass managementClass = new ManagementClass("Win32_BIOS");
		ManagementObjectCollection instances = managementClass.GetInstances();
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = instances.GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
				result = "v" + managementObject.Properties["Name"].Value.ToString();
			}
		}
		return result;
	}

	private void button_Restart_Click(object sender, EventArgs e)
	{
		Restart();
	}

	public void Exec(string str)
	{
		try
		{
			using Process process = new Process();
			process.StartInfo.FileName = "cmd.exe";
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.RedirectStandardInput = true;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.RedirectStandardError = true;
			process.StartInfo.CreateNoWindow = true;
			process.Start();
			process.StandardInput.WriteLine(str + "&exit");
			process.StandardInput.AutoFlush = true;
			process.WaitForExit();
			process.Close();
		}
		catch
		{
		}
	}

	public void Restart()
	{
		Exec("shutdown -r -f -t 0");
	}

	private void button_ShowBiosMenu_Click(object sender, EventArgs e)
	{
		bool flag = false;
		Out32(114u, 32u);
		Delay(5);
		Out32(115u, 170u);
		MessageBox.Show("BIOS hidden menu is open, please restart!");
		button_ShowBiosMenu.Text = "The menu has been opened";
	}

	private void label_CpuInfoShow_Click(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowsFormsApp1.Form1));
		this.label_BiosVer = new System.Windows.Forms.Label();
		this.label_BiosVerShow = new System.Windows.Forms.Label();
		this.button_ShowBiosMenu = new System.Windows.Forms.Button();
		this.button_Restart = new System.Windows.Forms.Button();
		this.label_CpuInfo = new System.Windows.Forms.Label();
		this.label_CpuInfoShow = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.label_BiosVer.AutoSize = true;
		this.label_BiosVer.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label_BiosVer.Location = new System.Drawing.Point(6, 59);
		this.label_BiosVer.Name = "label_BiosVer";
		this.label_BiosVer.Size = new System.Drawing.Size(109, 20);
		this.label_BiosVer.TabIndex = 0;
		this.label_BiosVer.Text = "BIOS Version：";
		this.label_BiosVerShow.AutoSize = true;
		this.label_BiosVerShow.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label_BiosVerShow.Location = new System.Drawing.Point(121, 59);
		this.label_BiosVerShow.Name = "label_BiosVerShow";
		this.label_BiosVerShow.Size = new System.Drawing.Size(65, 20);
		this.label_BiosVerShow.TabIndex = 1;
		this.label_BiosVerShow.Text = "bios test";
		this.button_ShowBiosMenu.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.button_ShowBiosMenu.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.button_ShowBiosMenu.Location = new System.Drawing.Point(77, 102);
		this.button_ShowBiosMenu.Name = "button_ShowBiosMenu";
		this.button_ShowBiosMenu.Size = new System.Drawing.Size(133, 37);
		this.button_ShowBiosMenu.TabIndex = 2;
		this.button_ShowBiosMenu.Text = "Open BIOS Menu";
		this.button_ShowBiosMenu.UseVisualStyleBackColor = true;
		this.button_ShowBiosMenu.Click += new System.EventHandler(button_ShowBiosMenu_Click);
		this.button_Restart.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.button_Restart.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.button_Restart.Location = new System.Drawing.Point(258, 102);
		this.button_Restart.Name = "button_Restart";
		this.button_Restart.Size = new System.Drawing.Size(133, 37);
		this.button_Restart.TabIndex = 3;
		this.button_Restart.Text = "Reboot";
		this.button_Restart.UseVisualStyleBackColor = true;
		this.button_Restart.Click += new System.EventHandler(button_Restart_Click);
		this.label_CpuInfo.AutoSize = true;
		this.label_CpuInfo.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label_CpuInfo.Location = new System.Drawing.Point(6, 20);
		this.label_CpuInfo.Name = "label_CpuInfo";
		this.label_CpuInfo.Size = new System.Drawing.Size(135, 20);
		this.label_CpuInfo.TabIndex = 4;
		this.label_CpuInfo.Text = "CPU Information：";
		this.label_CpuInfoShow.AutoSize = true;
		this.label_CpuInfoShow.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label_CpuInfoShow.Location = new System.Drawing.Point(138, 20);
		this.label_CpuInfoShow.Name = "label_CpuInfoShow";
		this.label_CpuInfoShow.Size = new System.Drawing.Size(62, 20);
		this.label_CpuInfoShow.TabIndex = 5;
		this.label_CpuInfoShow.Text = "cpu test";
		this.label_CpuInfoShow.Click += new System.EventHandler(label_CpuInfoShow_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(470, 151);
		base.Controls.Add(this.label_CpuInfoShow);
		base.Controls.Add(this.label_CpuInfo);
		base.Controls.Add(this.button_Restart);
		base.Controls.Add(this.button_ShowBiosMenu);
		base.Controls.Add(this.label_BiosVerShow);
		base.Controls.Add(this.label_BiosVer);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Form1";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "BIOS Menu Open APP";
		base.Load += new System.EventHandler(Form1_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
