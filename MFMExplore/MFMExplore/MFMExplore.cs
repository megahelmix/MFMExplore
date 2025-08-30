using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MFMExplore
{
	public partial class MFMExplore : Form
	{
		List<DosFileInfo> currentDir = null;
		public MFMExplore()
		{
			InitializeComponent();
		}

		private void comboBox_ComPortSelect_DropDown(object sender, EventArgs e)
		{
			comboBox_ComPortSelect.Items.Clear();
			comboBox_ComPortSelect.Items.AddRange(SerialPort.GetPortNames());
		}

		private void MFMExplore_Shown(object sender, EventArgs e)
		{
			CheckConnectButton();
		}

		private void comboBox_ComPortSelect_SelectedIndexChanged(object sender, EventArgs e)
		{
			CheckConnectButton();
		}

		private void CheckConnectButton()
		{
			if ((comboBox_ComPortSelect.SelectedIndex >= 0) && !string.IsNullOrEmpty(textBox_Baudrate.Text))
			{
				checkBox_Connect.Enabled = true;
			}
			else
			{
				checkBox_Connect.Enabled = false;
				checkBox_Connect.Checked = false;
			}
		}

		private void textBox_Baudrate_TextChanged(object sender, EventArgs e)
		{
			CheckConnectButton();
		}

		private void checkBox_Connect_CheckedChanged(object sender, EventArgs e)
		{
			if (checkBox_Connect.Checked)
			{
				int baudrate = Convert.ToInt32(textBox_Baudrate.Text);
				serialPort = new SerialPort((string)comboBox_ComPortSelect.SelectedItem, baudrate, Parity.None, 8, StopBits.One);
				serialPort.DataReceived += SerialPort_DataReceived;
				serialPort.Open();
				comboBox_ComPortSelect.Enabled = false;
				textBox_Baudrate.Enabled = false;
				checkBox_Connect.Text = "Disconnect";
			}
			else
			{
				serialPort.Close();
				serialPort.Dispose();
				comboBox_ComPortSelect.Enabled = true;
				textBox_Baudrate.Enabled = true;
				checkBox_Connect.Text = "Connect";
			}
			CheckSetReadButtons();
		}

		private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			string data = serialPort.ReadExisting();
			Invoke(new Action<string>(ProcessTerminalText), data);
		}

		const string cStrInputRegPrefix = "mfmInputReg:0x";
		private string termText = string.Empty;
		internal static char[] termEndChars = new char[] { '\r', '\n' };
		private void ProcessTerminalText(string obj)
		{
			textBox_Terminal.AppendText(obj);
			termText += obj;
			int idx = termText.LastIndexOf(cStrInputRegPrefix);
			if (idx >= 0)
			{
				string reg = termText.Substring(idx + cStrInputRegPrefix.Length);
				if (!string.IsNullOrEmpty(reg))
				{
					reg = reg.Split(termEndChars, StringSplitOptions.RemoveEmptyEntries)[0];
					if (byte.TryParse(reg, System.Globalization.NumberStyles.HexNumber, null, out byte regVal))
					{
						checkBox_SeekComplete.Checked = (regVal & 0x01) == 0;
						checkBox_Track0.Checked = (regVal & 0x02) == 0;
						if (checkBox_Track0.Checked)
						{
							lastCylinder = 0;
						}
						checkBox_Ready.Checked = (regVal & 0x04) == 0;
					}
				}
			}
			if (termEndChars.Contains(termText.Last()))
			{
				termText = string.Empty;
			}
		}

		private bool IsSerialPortOpen { get { return (serialPort != null) && serialPort.IsOpen; } }
		private void CheckSetReadButtons()
		{
			if (!string.IsNullOrEmpty(textBox_Cylinder.Text) && !string.IsNullOrEmpty(textBox_Head.Text) && IsSerialPortOpen)
			{
				button_SetPosition.Enabled = true;
				button_ReadTrack.Enabled = true;
			}
			else
			{
				button_SetPosition.Enabled = false;
				button_ReadTrack.Enabled = false;
			}
		}

		static int maxCylinder { get { return Properties.Settings.Default.MaxCylinder; } }
		static int maxHead { get { return Properties.Settings.Default.MaxHead; } }
		static int maxSector { get { return Properties.Settings.Default.MaxSector; } }
		private int lastCylinder = -1;
		private void button_SetPosition_Click(object sender, EventArgs e)
		{
			if (int.TryParse(textBox_Cylinder.Text, out int cyl) && int.TryParse(textBox_Head.Text, out int head))
			{
				if ((cyl >= 0) && (cyl <= maxCylinder) && (head >= 0) && (head <= maxHead))
				{
					serialPort.WriteLine($"s{head}{cyl}");
					if (cyl != lastCylinder)
					{
						lastCylinder = cyl;
						checkBox_SeekComplete.Checked = false;
					}
				}
				else
				{
					MessageBox.Show($"Cylinder must be between 0 and {maxCylinder}. Head must be between 0 and {maxHead}.", "Invalid Position", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				MessageBox.Show("Cylinder and Head must be numeric values.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void textBox_Cylinder_TextChanged(object sender, EventArgs e)
		{
			CheckSetReadButtons();
		}

		private void textBox_Cylinder_KeyPress(object sender, KeyPressEventArgs e)
		{
			AllowOnlyNumbers_KeyPress(sender, e);
		}

		private void AllowOnlyNumbers_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		private void textBox_Head_KeyPress(object sender, KeyPressEventArgs e)
		{
			AllowOnlyNumbers_KeyPress(sender, e);
		}

		private void textBox_Baudrate_KeyPress(object sender, KeyPressEventArgs e)
		{
			AllowOnlyNumbers_KeyPress(sender, e);
		}

		private void textBox_Head_TextChanged(object sender, EventArgs e)
		{
			CheckSetReadButtons();
		}

		private void button_ReadTrack_Click(object sender, EventArgs e)
		{
			string indexBinaryFile = Properties.Settings.Default.IndexBinaryFile;
			string mfmBinaryFile = Properties.Settings.Default.MFMbinaryFile;

			button_ReadTrack.Enabled = false;
			button_SetPosition_Click(sender, e);
			int cntr = 0;
			while (checkBox_SeekComplete.Checked == false)
			{
				cntr++;
				Application.DoEvents();
				Thread.Sleep(10);
			}
			Console.WriteLine($"Seek complete after {cntr} x 10ms");
			File.Delete(indexBinaryFile);
			File.Delete(mfmBinaryFile);
			using (Process mfmProcess = new Process())
			{
				mfmProcess.StartInfo.FileName = "python.exe";
				mfmProcess.StartInfo.Arguments = "mfmCapture.py";
				mfmProcess.StartInfo.RedirectStandardOutput = true;
				mfmProcess.StartInfo.UseShellExecute = false;
				mfmProcess.StartInfo.CreateNoWindow = true;
				mfmProcess.Start();
				mfmProcess.WaitForExit();
			}
			button_ReadTrack.Enabled = true;
			if (!File.Exists(indexBinaryFile) ||
				!File.Exists(mfmBinaryFile))
			{
				MessageBox.Show("Failed to capture track data.", "Capture Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else
			{
				MFMParser.MFMParse(indexBinaryFile, mfmBinaryFile);
			}
		}

		private void button_AnalyzeOnly_Click(object sender, EventArgs e)
		{
			string indexBinaryFile = Properties.Settings.Default.IndexBinaryFile;
			string mfmBinaryFile = Properties.Settings.Default.MFMbinaryFile;

			if (!File.Exists(indexBinaryFile) ||
				!File.Exists(mfmBinaryFile))
			{
				MessageBox.Show("Failed to capture track data.", "Capture Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else
			{
				MFMParser.MFMParse(indexBinaryFile, mfmBinaryFile);
			}
		}

		private void textBox_BootCyl_KeyPress(object sender, KeyPressEventArgs e)
		{
			AllowOnlyNumbers_KeyPress(sender, e);
		}

		private void textBox_BootHead_KeyPress(object sender, KeyPressEventArgs e)
		{
			AllowOnlyNumbers_KeyPress(sender, e);
		}

		private void textBox_BootSec_KeyPress(object sender, KeyPressEventArgs e)
		{
			AllowOnlyNumbers_KeyPress(sender, e);
		}

		private void CheckSetAnalyzeButton()
		{
			if (!string.IsNullOrEmpty(textBox_BootCyl.Text) && !string.IsNullOrEmpty(textBox_BootHead.Text) && !string.IsNullOrEmpty(textBox_BootSec.Text))
			{
				button_BootAnalyze.Enabled = true;
			}
			else
			{
				button_BootAnalyze.Enabled = false;
			}
		}

		private void textBox_BootCyl_TextChanged(object sender, EventArgs e)
		{
			CheckSetAnalyzeButton();
		}

		private void textBox_BootHead_TextChanged(object sender, EventArgs e)
		{
			CheckSetAnalyzeButton();
		}

		private void textBox_BootSec_TextChanged(object sender, EventArgs e)
		{
			CheckSetAnalyzeButton();
		}

		private byte[] RetrieveSector(int cyl, int head, int sec)
		{
			if (cyl > maxCylinder)
			{
				MessageBox.Show($"Cylinder must be between 0 and {maxCylinder}.", "Invalid Cylinder", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return null;
			}
			if (head > maxHead)
			{
				MessageBox.Show($"Head must be between 0 and {maxHead}.", "Invalid Head", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return null;
			}
			if (sec < 1 || sec > maxSector)
			{
				MessageBox.Show($"Sector must be between 1 and {maxSector}.", "Invalid Sector", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return null;
			}
			// check if sector is cached
			string cylPath = MFMParser.GetCylinderCachePath(cyl);
			string cacheFileName = Path.Combine(cylPath, MFMParser.GetSectorCacheFileName(head, sec));
			if (!File.Exists(cacheFileName))
			{
				if (!IsSerialPortOpen)
				{
					MessageBox.Show("Arduino is not connected.", "Not Connected", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return null;
				}
				textBox_Cylinder.Text = cyl.ToString();
				textBox_Head.Text = head.ToString();
				button_ReadTrack_Click(null, null);
			}
			if (File.Exists(cacheFileName))
			{
				byte[] sectorData = File.ReadAllBytes(cacheFileName);
				if (sectorData.Length != MFMParser.sectorSize)
				{
					MessageBox.Show($"Sector C{cyl} H{head} S{sec} is corrupted (size {sectorData.Length} bytes).", "Sector Corrupted", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return null;
				}
				return sectorData;
			}
			MessageBox.Show($"Failed to retrieve sector C{cyl} H{head} S{sec}.", "Sector Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return null;
		}

		private byte[] RetrieveSector(int lba)
		{
			MFMParser.LBAToCHS(lba, out int cyl, out int head, out int sec);
			return RetrieveSector(cyl, head, sec);
		}

		private void button_BootAnalyze_Click(object sender, EventArgs e)
		{
			int cyl = Convert.ToInt32(textBox_BootCyl.Text);
			int head = Convert.ToInt32(textBox_BootHead.Text);
			int sec = Convert.ToInt32(textBox_BootSec.Text);
			byte[] sectorData = RetrieveSector(cyl, head, sec);
			if (sectorData != null)
			{
				MFMParser.BootSectorInfo = new BootSectorInfo(sectorData);
				if (MFMParser.BootSectorInfo.BootSectorId != 0xAA55)
				{
					MessageBox.Show($"Boot sector C{cyl} H{head} S{sec} is invalid (missing 0xAA55 signature).", "Invalid Boot Sector", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				else
				{
					if (MFMParser.BootSectorInfo.BytesPerSector != MFMParser.sectorSize)
					{
						MessageBox.Show($"Boot sector C{cyl} H{head} S{sec} has unexpected bytes/sector value of {MFMParser.BootSectorInfo.BytesPerSector}.", "Unexpected Boot Sector", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					else
					{
						MessageBox.Show(MFMParser.BootSectorInfo.ToString(), "Boot Sector Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
						// read root directory

						List<byte> rootDirData = new List<byte>(MFMParser.BootSectorInfo.rootDirSectors * MFMParser.BootSectorInfo.BytesPerSector);
						for (int s = 0; s < MFMParser.BootSectorInfo.rootDirSectors; s++)
						{
							byte[] dirSectorData = RetrieveSector(MFMParser.BootSectorInfo.rootDirStartSector + s);
							if (dirSectorData == null)
							{
								MessageBox.Show("Failed to read root directory.", "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
								return;
							}
							rootDirData.AddRange(dirSectorData);
						}
						currentDir = new List<DosFileInfo>();
						for (int entry = 0; entry < MFMParser.BootSectorInfo.MaxRootDirEntries; entry++)
						{
							DosFileInfo dosFile = new DosFileInfo(rootDirData, entry);
							if (!dosFile.isValid)
							{
								break;
							}
							currentDir.Add(dosFile);
						}
						ShowFilesInListBox();
					}
				}
			}
		}

		private void ShowFilesInListBox()
		{
			checkedListBox_DosFiles.Items.Clear();
			if (currentDir != null)
			{
				foreach (DosFileInfo dosFile in currentDir)
				{
					if (dosFile.isDeleted && !checkBox_ShowDeletedFiles.Checked)
					{
						continue;
					}
					checkedListBox_DosFiles.Items.Add(dosFile.ToString());
				}
			}
		}

		private void checkBox_ShowDeletedFiles_CheckedChanged(object sender, EventArgs e)
		{
			ShowFilesInListBox();
		}

		private void checkedListBox_DosFiles_SelectedIndexChanged(object sender, EventArgs e)
		{
			for (int idx = 0; idx < checkedListBox_DosFiles.Items.Count; idx++)
			{
				if (idx != checkedListBox_DosFiles.SelectedIndex)
					checkedListBox_DosFiles.SetItemChecked(idx, false);
			}
		}
	}
}
