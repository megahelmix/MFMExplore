using System;
using System.Windows.Forms;

namespace MFMExplore
{
	internal static class Program
	{
		/// <summary>
		/// Der Haupteinstiegspunkt für die Anwendung.
		/// </summary>
		[STAThread]
		static void Main()
		{
			Logging.Configure("MFMExplore");
			Logging.Info("MFMExplore started.");
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MFMExplore());
		}
	}
}
