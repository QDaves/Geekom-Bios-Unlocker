using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace WindowsFormsApp1;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(new Form1());
	}

	private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		string name = "WindowsFormsApp1.libs." + new AssemblyName(args.Name).Name + ".dll";
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
		if (stream == null)
		{
			return null;
		}
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, array.Length);
		return Assembly.Load(array);
	}
}
