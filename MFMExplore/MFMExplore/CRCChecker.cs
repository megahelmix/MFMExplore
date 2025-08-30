using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MFMExplore
{
	internal class CRCChecker
	{
		internal static string ByteArrayToHexString(byte[] ba)
		{
			StringBuilder hex = new StringBuilder(ba.Length * 2);
			foreach (byte b in ba)
				hex.AppendFormat("{0:x2}", b);
			return hex.ToString();
		}

		internal static bool DoCRCCheck(string argStr, byte[] data, UInt32 crc)
		{
			string stdout;
			UInt32 crcCalc = 0;
			using (Process crcProcess = new Process())
			{
				crcProcess.StartInfo.FileName = "reveng.exe";
				crcProcess.StartInfo.Arguments = argStr + " " + ByteArrayToHexString(data);
				crcProcess.StartInfo.RedirectStandardOutput = true;
				crcProcess.StartInfo.UseShellExecute = false;
				crcProcess.StartInfo.CreateNoWindow = true;
				crcProcess.Start();
				crcProcess.WaitForExit();
				stdout = crcProcess.StandardOutput.ReadToEnd();
			}
			if (!string.IsNullOrEmpty(stdout))
			{
				if (!UInt32.TryParse(stdout.Split(MFMExplore.termEndChars, StringSplitOptions.RemoveEmptyEntries)[0], System.Globalization.NumberStyles.AllowHexSpecifier, null, out crcCalc))
				{
					Console.WriteLine($"Invalid output of reveng.exe: {stdout}");
				}
				else if (crcCalc != crc)
				{
					Console.WriteLine("CRC Error");
				}
			}
			return crcCalc != crc;
		}
	}
}
