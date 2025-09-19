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
		List<DosFileInfo> currentVisibleDir = null;
		List<string> currentDirNames = null;
		List<UInt16> FatClusters = null;
		public MFMExplore()
		{
			InitializeComponent();
			int logicPort = Properties.Settings.Default.LogicAnalyzerPort;
			System.Net.NetworkInformation.IPGlobalProperties iPGlobalProperties = System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties();
			System.Net.IPEndPoint[] iPEndPoints = iPGlobalProperties.GetActiveTcpListeners();
			if (!iPEndPoints.Any(ep => ep.Port == logicPort))
			{
				Process psi = new Process();
				psi.StartInfo.FileName = Properties.Settings.Default.LogicAnalyzerStart;
				psi.StartInfo.Arguments = $"--automation --automationPort {logicPort}";
				psi.StartInfo.CreateNoWindow = true;
				psi.StartInfo.UseShellExecute = false;
				psi.Start();
			}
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
				if (IsSerialPortOpen)
					serialPort.WriteLine("i");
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
					Thread.Sleep(100); // wait a little for head switching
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

						// read FAT area
						List<List<byte>> fats = new List<List<byte>>(MFMParser.BootSectorInfo.NumFATs);
						for (int f = 0; f < MFMParser.BootSectorInfo.NumFATs; f++)
						{
							List<byte> fatData = new List<byte>(MFMParser.BootSectorInfo.SectorsPerFAT * MFMParser.BootSectorInfo.BytesPerSector);
							int fatStartSector = MFMParser.BootSectorInfo.FatStartSector + f * MFMParser.BootSectorInfo.SectorsPerFAT;
							for (int s = 0; s < MFMParser.BootSectorInfo.SectorsPerFAT; s++)
							{
								byte[] fatSectorData = RetrieveSector(fatStartSector + s);
								if (fatSectorData == null)
								{
									MessageBox.Show("Failed to read FAT area.", "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
									return;
								}
								fatData.AddRange(fatSectorData);
							}
							fats.Add(fatData);
						}
						if (!Utils.ByteArrayCompare(fats[0].ToArray(), fats[1].ToArray()))
						{
							MessageBox.Show("Warning: FAT copies do not match!", "FAT Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						}
						// convert FAT to cluster list
						FatClusters = new List<UInt16>(fats[0].Count / 2);
						for (int i = 0; i < fats[0].Count; i += 2)
						{
							FatClusters.Add(MFMParser.GetWordFromBytes(fats[0].ToArray(), i));
						}
						if (FatClusters[0] != 0xFFF8)
						{
							MessageBox.Show($"Warning: Unexpected FAT[0] value 0x{FatClusters[0].ToString("X04")}!", "FAT Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						}
						// check for bad clusters
						for (int c = 2; c < FatClusters.Count; c++)
						{
							if (FatClusters[c] == 0xFFF7)
							{
								MessageBox.Show($"Warning: Bad cluster found at FAT[{c}]!", "FAT Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
							}
						}
						// read root directory
						bool flowControl = LoadRootDirectory();
						if (!flowControl)
						{
							return;
						}
					}
				}
			}
		}

		private bool LoadRootDirectory()
		{
			currentDirNames = new List<string>();
			List<byte> rootDirData = new List<byte>(MFMParser.BootSectorInfo.RootDirSectors * MFMParser.BootSectorInfo.BytesPerSector);
			for (int s = 0; s < MFMParser.BootSectorInfo.RootDirSectors; s++)
			{
				byte[] dirSectorData = RetrieveSector(MFMParser.BootSectorInfo.RootDirStartSector + s);
				if (dirSectorData == null)
				{
					MessageBox.Show("Failed to read root directory.", "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return false;
				}
				rootDirData.AddRange(dirSectorData);
			}
			ChangeDirectory(rootDirData);
			return true;
		}

		private void ChangeDirectory(List<byte> dirData, string dirName = null)
		{
			if (!string.IsNullOrEmpty(dirName) && (dirName != "."))
			{
				if (dirName == "..")
				{
					if (currentDirNames.Count > 0)
					{
						currentDirNames.RemoveAt(currentDirNames.Count - 1);
					}
				}
				else
				{
					currentDirNames.Add(dirName);
				}
			}
			currentDir = new List<DosFileInfo>();
			for (int entry = 0; entry < MFMParser.BootSectorInfo.MaxRootDirEntries; entry++)
			{
				DosFileInfo dosFile = new DosFileInfo(dirData, entry);
				if (!dosFile.isValid)
				{
					break;
				}
				currentDir.Add(dosFile);
			}
			ShowFilesInListBox();
			textBox_CurrentDirectory.Text = "\\" + string.Join("\\", currentDirNames);
		}

		private void ShowFilesInListBox()
		{
			checkedListBox_DosFiles.Items.Clear();
			currentVisibleDir = new List<DosFileInfo>();
			if (currentDir != null)
			{
				foreach (DosFileInfo dosFile in currentDir)
				{
					if (dosFile.IsDeleted && !checkBox_ShowDeletedFiles.Checked)
					{
						continue;
					}
					currentVisibleDir.Add(dosFile);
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

		private void checkedListBox_DosFiles_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			int idx = checkedListBox_DosFiles.SelectedIndex;
			if ((idx >= 0) && (currentVisibleDir != null) && (currentVisibleDir.Count > idx))
			{
				DosFileInfo dosFile = currentVisibleDir[idx];
				if (dosFile.IsVolumeId)
				{
					MessageBox.Show("Volume ID entry cannot be extracted.", "Not Supported", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}
				if (dosFile.IsDeleted)
				{
					MessageBox.Show("Cannot extract deleted files.", "Not Supported", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}
				if (dosFile.StartCluster < 2)
				{
					if ((dosFile.StartCluster == 0) && dosFile.IsDirectory && (currentDirNames.Count == 1))
					{
						// read root directory
						LoadRootDirectory();
					}
					else
					{
						MessageBox.Show("Invalid start cluster.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					return;
				}
				List<byte> fileData = new List<byte>((int)dosFile.FileSize);
				UInt16 currentCluster = dosFile.StartCluster;
				while (currentCluster < 0xFFF7)
				{
					if (currentCluster >= MFMParser.BootSectorInfo.TotalClusters + 2)
					{
						MessageBox.Show("File has invalid cluster chain.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Error);
						return;
					}
					int lba = MFMParser.ClusterToLBA(currentCluster);
					currentCluster = FatClusters[currentCluster];
					for (int s = 0; s < MFMParser.BootSectorInfo.SectorsPerCluster; s++)
					{
						byte[] sectorData = RetrieveSector(lba + s);
						if (sectorData == null)
						{
							MessageBox.Show("Failed to read file data.", "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
							return;
						}
						fileData.AddRange(sectorData);
						if (!dosFile.IsDirectory && (fileData.Count >= dosFile.FileSize))
						{
							break;
						}
					}
					if (!dosFile.IsDirectory && (fileData.Count >= dosFile.FileSize))
					{
						break;
					}
				}
				if (currentCluster == 0xFFF7)
				{
					MessageBox.Show("File has bad cluster in chain.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				if (fileData.Count < dosFile.FileSize)
				{
					MessageBox.Show("File data is incomplete.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				if (currentCluster < 0xFFF8)
				{
					MessageBox.Show("File has invalid end of cluster chain.", "Invalid File", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				if (dosFile.IsDirectory)
				{
					ChangeDirectory(fileData, dosFile.FullName);
				}
				else
				{
					SaveFileDialog sfd = new SaveFileDialog();
					sfd.FileName = dosFile.FullName;
					if (sfd.ShowDialog() == DialogResult.OK)
					{
						File.WriteAllBytes(sfd.FileName, fileData.Take((int)dosFile.FileSize).ToArray());
						FileInfo dosFileInfo = new FileInfo(sfd.FileName);
						dosFileInfo.LastWriteTime = dosFile.lastModDatim;
						MessageBox.Show($"File {dosFile.FullName} extracted successfully.", "File Extracted", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
				}
			}
		}

		private void button_SaveFreeClusters_Click(object sender, EventArgs e)
		{
			if (FatClusters == null)
			{
				MessageBox.Show("FAT not loaded. Please analyze boot sector first.", "FAT Not Loaded", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			// select directory
			FolderBrowserDialog fbd = new FolderBrowserDialog();
			if (fbd.ShowDialog() == DialogResult.OK)
			{
				for (ushort c = 2; c < FatClusters.Count; c++)
				{
					if (FatClusters[c] == 0x0000)
					{
						List<byte> fileData = new List<byte>((int)MFMParser.BootSectorInfo.BytesPerSector * MFMParser.BootSectorInfo.SectorsPerCluster);
						int lba = MFMParser.ClusterToLBA(c);
						for (int s = 0; s < MFMParser.BootSectorInfo.SectorsPerCluster; s++)
						{
							byte[] sectorData = RetrieveSector(lba + s);
							if (sectorData == null)
							{
								MessageBox.Show("Failed to read file data.", "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
								return;
							}
							fileData.AddRange(sectorData);
						}
						string fileName = Path.Combine(fbd.SelectedPath, $"FREECLUSTER_{c.ToString("X04")}.bin");
						File.WriteAllBytes(fileName, fileData.ToArray());
					}
				}
			}
		}
	}
}
