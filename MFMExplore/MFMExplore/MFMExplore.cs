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
						checkBox_Ready.Checked = (regVal & 0x04) == 0;
					}
				}
			}
			if (termEndChars.Contains(termText.Last()))
			{
				termText = string.Empty;
			}
		}

		private void CheckSetReadButtons()
		{
			if (!string.IsNullOrEmpty(textBox_Cylinder.Text) && !string.IsNullOrEmpty(textBox_Head.Text) && (serialPort != null) && serialPort.IsOpen)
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

		const int maxCylinder = 625;
		const int maxHead = 7;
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
	}
}
