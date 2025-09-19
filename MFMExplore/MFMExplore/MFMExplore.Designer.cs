namespace MFMExplore
{
	partial class MFMExplore
	{
		/// <summary>
		/// Erforderliche Designervariable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Verwendete Ressourcen bereinigen.
		/// </summary>
		/// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Vom Windows Form-Designer generierter Code

		/// <summary>
		/// Erforderliche Methode für die Designerunterstützung.
		/// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.button_AnalyzeOnly = new System.Windows.Forms.Button();
			this.button_ReadTrack = new System.Windows.Forms.Button();
			this.button_SetPosition = new System.Windows.Forms.Button();
			this.textBox_Head = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.textBox_Cylinder = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.checkBox_SeekComplete = new System.Windows.Forms.CheckBox();
			this.checkBox_Ready = new System.Windows.Forms.CheckBox();
			this.checkBox_Track0 = new System.Windows.Forms.CheckBox();
			this.groupBox_ArduinoConnect = new System.Windows.Forms.GroupBox();
			this.label5 = new System.Windows.Forms.Label();
			this.textBox_Terminal = new System.Windows.Forms.TextBox();
			this.checkBox_Connect = new System.Windows.Forms.CheckBox();
			this.label2 = new System.Windows.Forms.Label();
			this.textBox_Baudrate = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.comboBox_ComPortSelect = new System.Windows.Forms.ComboBox();
			this.serialPort = new System.IO.Ports.SerialPort(this.components);
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.textBox_CurrentDirectory = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.checkedListBox_DosFiles = new System.Windows.Forms.CheckedListBox();
			this.checkBox_ShowDeletedFiles = new System.Windows.Forms.CheckBox();
			this.button_BootAnalyze = new System.Windows.Forms.Button();
			this.textBox_BootSec = new System.Windows.Forms.TextBox();
			this.textBox_BootHead = new System.Windows.Forms.TextBox();
			this.textBox_BootCyl = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.button_SaveFreeClusters = new System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.groupBox_ArduinoConnect.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.button_AnalyzeOnly);
			this.groupBox1.Controls.Add(this.button_ReadTrack);
			this.groupBox1.Controls.Add(this.button_SetPosition);
			this.groupBox1.Controls.Add(this.textBox_Head);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.textBox_Cylinder);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.checkBox_SeekComplete);
			this.groupBox1.Controls.Add(this.checkBox_Ready);
			this.groupBox1.Controls.Add(this.checkBox_Track0);
			this.groupBox1.Location = new System.Drawing.Point(281, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(173, 212);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Control-signals";
			// 
			// button_AnalyzeOnly
			// 
			this.button_AnalyzeOnly.Location = new System.Drawing.Point(7, 181);
			this.button_AnalyzeOnly.Name = "button_AnalyzeOnly";
			this.button_AnalyzeOnly.Size = new System.Drawing.Size(157, 23);
			this.button_AnalyzeOnly.TabIndex = 9;
			this.button_AnalyzeOnly.Text = "Analyze latest MFM data";
			this.button_AnalyzeOnly.UseVisualStyleBackColor = true;
			this.button_AnalyzeOnly.Click += new System.EventHandler(this.button_AnalyzeOnly_Click);
			// 
			// button_ReadTrack
			// 
			this.button_ReadTrack.Enabled = false;
			this.button_ReadTrack.Location = new System.Drawing.Point(89, 150);
			this.button_ReadTrack.Name = "button_ReadTrack";
			this.button_ReadTrack.Size = new System.Drawing.Size(75, 23);
			this.button_ReadTrack.TabIndex = 8;
			this.button_ReadTrack.Text = "Read track";
			this.button_ReadTrack.UseVisualStyleBackColor = true;
			this.button_ReadTrack.Click += new System.EventHandler(this.button_ReadTrack_Click);
			// 
			// button_SetPosition
			// 
			this.button_SetPosition.Enabled = false;
			this.button_SetPosition.Location = new System.Drawing.Point(7, 151);
			this.button_SetPosition.Name = "button_SetPosition";
			this.button_SetPosition.Size = new System.Drawing.Size(75, 23);
			this.button_SetPosition.TabIndex = 7;
			this.button_SetPosition.Text = "Set position";
			this.button_SetPosition.UseVisualStyleBackColor = true;
			this.button_SetPosition.Click += new System.EventHandler(this.button_SetPosition_Click);
			// 
			// textBox_Head
			// 
			this.textBox_Head.Location = new System.Drawing.Point(59, 118);
			this.textBox_Head.Name = "textBox_Head";
			this.textBox_Head.Size = new System.Drawing.Size(15, 20);
			this.textBox_Head.TabIndex = 6;
			this.textBox_Head.TextChanged += new System.EventHandler(this.textBox_Head_TextChanged);
			this.textBox_Head.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Head_KeyPress);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(4, 121);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(36, 13);
			this.label4.TabIndex = 5;
			this.label4.Text = "Head:";
			// 
			// textBox_Cylinder
			// 
			this.textBox_Cylinder.Location = new System.Drawing.Point(59, 91);
			this.textBox_Cylinder.Name = "textBox_Cylinder";
			this.textBox_Cylinder.Size = new System.Drawing.Size(25, 20);
			this.textBox_Cylinder.TabIndex = 5;
			this.textBox_Cylinder.TextChanged += new System.EventHandler(this.textBox_Cylinder_TextChanged);
			this.textBox_Cylinder.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Cylinder_KeyPress);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(4, 94);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(47, 13);
			this.label3.TabIndex = 3;
			this.label3.Text = "Cylinder:";
			// 
			// checkBox_SeekComplete
			// 
			this.checkBox_SeekComplete.AutoSize = true;
			this.checkBox_SeekComplete.Location = new System.Drawing.Point(7, 44);
			this.checkBox_SeekComplete.Name = "checkBox_SeekComplete";
			this.checkBox_SeekComplete.Size = new System.Drawing.Size(98, 17);
			this.checkBox_SeekComplete.TabIndex = 2;
			this.checkBox_SeekComplete.Text = "Seek Complete";
			this.checkBox_SeekComplete.UseVisualStyleBackColor = true;
			// 
			// checkBox_Ready
			// 
			this.checkBox_Ready.AutoSize = true;
			this.checkBox_Ready.Location = new System.Drawing.Point(7, 20);
			this.checkBox_Ready.Name = "checkBox_Ready";
			this.checkBox_Ready.Size = new System.Drawing.Size(57, 17);
			this.checkBox_Ready.TabIndex = 1;
			this.checkBox_Ready.Text = "Ready";
			this.checkBox_Ready.UseVisualStyleBackColor = true;
			// 
			// checkBox_Track0
			// 
			this.checkBox_Track0.AutoCheck = false;
			this.checkBox_Track0.AutoSize = true;
			this.checkBox_Track0.Location = new System.Drawing.Point(7, 67);
			this.checkBox_Track0.Name = "checkBox_Track0";
			this.checkBox_Track0.Size = new System.Drawing.Size(60, 17);
			this.checkBox_Track0.TabIndex = 0;
			this.checkBox_Track0.Text = "Track0";
			this.checkBox_Track0.UseVisualStyleBackColor = true;
			// 
			// groupBox_ArduinoConnect
			// 
			this.groupBox_ArduinoConnect.Controls.Add(this.label5);
			this.groupBox_ArduinoConnect.Controls.Add(this.textBox_Terminal);
			this.groupBox_ArduinoConnect.Controls.Add(this.checkBox_Connect);
			this.groupBox_ArduinoConnect.Controls.Add(this.label2);
			this.groupBox_ArduinoConnect.Controls.Add(this.textBox_Baudrate);
			this.groupBox_ArduinoConnect.Controls.Add(this.label1);
			this.groupBox_ArduinoConnect.Controls.Add(this.comboBox_ComPortSelect);
			this.groupBox_ArduinoConnect.Location = new System.Drawing.Point(12, 12);
			this.groupBox_ArduinoConnect.Name = "groupBox_ArduinoConnect";
			this.groupBox_ArduinoConnect.Size = new System.Drawing.Size(263, 212);
			this.groupBox_ArduinoConnect.TabIndex = 1;
			this.groupBox_ArduinoConnect.TabStop = false;
			this.groupBox_ArduinoConnect.Text = "Arduino Connect";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(6, 91);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(50, 13);
			this.label5.TabIndex = 6;
			this.label5.Text = "Terminal:";
			// 
			// textBox_Terminal
			// 
			this.textBox_Terminal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.textBox_Terminal.Location = new System.Drawing.Point(13, 114);
			this.textBox_Terminal.Multiline = true;
			this.textBox_Terminal.Name = "textBox_Terminal";
			this.textBox_Terminal.ReadOnly = true;
			this.textBox_Terminal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox_Terminal.Size = new System.Drawing.Size(237, 85);
			this.textBox_Terminal.TabIndex = 5;
			// 
			// checkBox_Connect
			// 
			this.checkBox_Connect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.checkBox_Connect.Appearance = System.Windows.Forms.Appearance.Button;
			this.checkBox_Connect.AutoSize = true;
			this.checkBox_Connect.Enabled = false;
			this.checkBox_Connect.Location = new System.Drawing.Point(193, 48);
			this.checkBox_Connect.Name = "checkBox_Connect";
			this.checkBox_Connect.Size = new System.Drawing.Size(57, 23);
			this.checkBox_Connect.TabIndex = 4;
			this.checkBox_Connect.Text = "Connect";
			this.checkBox_Connect.UseVisualStyleBackColor = true;
			this.checkBox_Connect.CheckedChanged += new System.EventHandler(this.checkBox_Connect_CheckedChanged);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(6, 53);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(53, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "Baudrate:";
			// 
			// textBox_Baudrate
			// 
			this.textBox_Baudrate.Location = new System.Drawing.Point(80, 50);
			this.textBox_Baudrate.Name = "textBox_Baudrate";
			this.textBox_Baudrate.Size = new System.Drawing.Size(81, 20);
			this.textBox_Baudrate.TabIndex = 2;
			this.textBox_Baudrate.Text = "115200";
			this.textBox_Baudrate.TextChanged += new System.EventHandler(this.textBox_Baudrate_TextChanged);
			this.textBox_Baudrate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Baudrate_KeyPress);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(6, 25);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(58, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "Serial-Port:";
			// 
			// comboBox_ComPortSelect
			// 
			this.comboBox_ComPortSelect.FormattingEnabled = true;
			this.comboBox_ComPortSelect.Location = new System.Drawing.Point(80, 22);
			this.comboBox_ComPortSelect.Name = "comboBox_ComPortSelect";
			this.comboBox_ComPortSelect.Size = new System.Drawing.Size(81, 21);
			this.comboBox_ComPortSelect.TabIndex = 0;
			this.comboBox_ComPortSelect.DropDown += new System.EventHandler(this.comboBox_ComPortSelect_DropDown);
			this.comboBox_ComPortSelect.SelectedIndexChanged += new System.EventHandler(this.comboBox_ComPortSelect_SelectedIndexChanged);
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.button_SaveFreeClusters);
			this.groupBox2.Controls.Add(this.textBox_CurrentDirectory);
			this.groupBox2.Controls.Add(this.label7);
			this.groupBox2.Controls.Add(this.checkedListBox_DosFiles);
			this.groupBox2.Controls.Add(this.checkBox_ShowDeletedFiles);
			this.groupBox2.Controls.Add(this.button_BootAnalyze);
			this.groupBox2.Controls.Add(this.textBox_BootSec);
			this.groupBox2.Controls.Add(this.textBox_BootHead);
			this.groupBox2.Controls.Add(this.textBox_BootCyl);
			this.groupBox2.Controls.Add(this.label6);
			this.groupBox2.Location = new System.Drawing.Point(13, 231);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(441, 370);
			this.groupBox2.TabIndex = 2;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Partition Analyzer";
			// 
			// textBox_CurrentDirectory
			// 
			this.textBox_CurrentDirectory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.textBox_CurrentDirectory.Location = new System.Drawing.Point(72, 54);
			this.textBox_CurrentDirectory.Name = "textBox_CurrentDirectory";
			this.textBox_CurrentDirectory.ReadOnly = true;
			this.textBox_CurrentDirectory.Size = new System.Drawing.Size(363, 20);
			this.textBox_CurrentDirectory.TabIndex = 17;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(6, 57);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(52, 13);
			this.label7.TabIndex = 16;
			this.label7.Text = "Directory:";
			// 
			// checkedListBox_DosFiles
			// 
			this.checkedListBox_DosFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.checkedListBox_DosFiles.CheckOnClick = true;
			this.checkedListBox_DosFiles.FormattingEnabled = true;
			this.checkedListBox_DosFiles.Location = new System.Drawing.Point(13, 80);
			this.checkedListBox_DosFiles.Name = "checkedListBox_DosFiles";
			this.checkedListBox_DosFiles.Size = new System.Drawing.Size(419, 244);
			this.checkedListBox_DosFiles.TabIndex = 15;
			this.checkedListBox_DosFiles.SelectedIndexChanged += new System.EventHandler(this.checkedListBox_DosFiles_SelectedIndexChanged);
			this.checkedListBox_DosFiles.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.checkedListBox_DosFiles_MouseDoubleClick);
			// 
			// checkBox_ShowDeletedFiles
			// 
			this.checkBox_ShowDeletedFiles.AutoSize = true;
			this.checkBox_ShowDeletedFiles.Location = new System.Drawing.Point(275, 23);
			this.checkBox_ShowDeletedFiles.Name = "checkBox_ShowDeletedFiles";
			this.checkBox_ShowDeletedFiles.Size = new System.Drawing.Size(112, 17);
			this.checkBox_ShowDeletedFiles.TabIndex = 14;
			this.checkBox_ShowDeletedFiles.Text = "Show deleted files";
			this.checkBox_ShowDeletedFiles.UseVisualStyleBackColor = true;
			this.checkBox_ShowDeletedFiles.CheckedChanged += new System.EventHandler(this.checkBox_ShowDeletedFiles_CheckedChanged);
			// 
			// button_BootAnalyze
			// 
			this.button_BootAnalyze.Enabled = false;
			this.button_BootAnalyze.Location = new System.Drawing.Point(192, 19);
			this.button_BootAnalyze.Name = "button_BootAnalyze";
			this.button_BootAnalyze.Size = new System.Drawing.Size(75, 23);
			this.button_BootAnalyze.TabIndex = 13;
			this.button_BootAnalyze.Text = "Analyze";
			this.button_BootAnalyze.UseVisualStyleBackColor = true;
			this.button_BootAnalyze.Click += new System.EventHandler(this.button_BootAnalyze_Click);
			// 
			// textBox_BootSec
			// 
			this.textBox_BootSec.Location = new System.Drawing.Point(159, 21);
			this.textBox_BootSec.Name = "textBox_BootSec";
			this.textBox_BootSec.Size = new System.Drawing.Size(20, 20);
			this.textBox_BootSec.TabIndex = 12;
			this.textBox_BootSec.TextChanged += new System.EventHandler(this.textBox_BootSec_TextChanged);
			this.textBox_BootSec.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_BootSec_KeyPress);
			// 
			// textBox_BootHead
			// 
			this.textBox_BootHead.Location = new System.Drawing.Point(138, 21);
			this.textBox_BootHead.Name = "textBox_BootHead";
			this.textBox_BootHead.Size = new System.Drawing.Size(15, 20);
			this.textBox_BootHead.TabIndex = 11;
			this.textBox_BootHead.TextChanged += new System.EventHandler(this.textBox_BootHead_TextChanged);
			this.textBox_BootHead.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_BootHead_KeyPress);
			// 
			// textBox_BootCyl
			// 
			this.textBox_BootCyl.Location = new System.Drawing.Point(107, 21);
			this.textBox_BootCyl.Name = "textBox_BootCyl";
			this.textBox_BootCyl.Size = new System.Drawing.Size(25, 20);
			this.textBox_BootCyl.TabIndex = 10;
			this.textBox_BootCyl.TextChanged += new System.EventHandler(this.textBox_BootCyl_TextChanged);
			this.textBox_BootCyl.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_BootCyl_KeyPress);
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(8, 23);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(93, 13);
			this.label6.TabIndex = 0;
			this.label6.Text = "boot-sector c/h/s:";
			// 
			// button_SaveFreeClusters
			// 
			this.button_SaveFreeClusters.Location = new System.Drawing.Point(13, 341);
			this.button_SaveFreeClusters.Name = "button_SaveFreeClusters";
			this.button_SaveFreeClusters.Size = new System.Drawing.Size(183, 23);
			this.button_SaveFreeClusters.TabIndex = 18;
			this.button_SaveFreeClusters.Text = "Save Free/Deleted Clusters";
			this.button_SaveFreeClusters.UseVisualStyleBackColor = true;
			this.button_SaveFreeClusters.Click += new System.EventHandler(this.button_SaveFreeClusters_Click);
			// 
			// MFMExplore
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(468, 613);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox_ArduinoConnect);
			this.Controls.Add(this.groupBox1);
			this.Name = "MFMExplore";
			this.Text = "MFMExplore";
			this.Shown += new System.EventHandler(this.MFMExplore_Shown);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox_ArduinoConnect.ResumeLayout(false);
			this.groupBox_ArduinoConnect.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.CheckBox checkBox_Track0;
		private System.Windows.Forms.CheckBox checkBox_SeekComplete;
		private System.Windows.Forms.CheckBox checkBox_Ready;
		private System.Windows.Forms.GroupBox groupBox_ArduinoConnect;
		private System.Windows.Forms.ComboBox comboBox_ComPortSelect;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox textBox_Baudrate;
		private System.Windows.Forms.CheckBox checkBox_Connect;
		private System.Windows.Forms.Button button_ReadTrack;
		private System.Windows.Forms.Button button_SetPosition;
		private System.Windows.Forms.TextBox textBox_Head;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox textBox_Cylinder;
		private System.Windows.Forms.Label label3;
		private System.IO.Ports.SerialPort serialPort;
		private System.Windows.Forms.TextBox textBox_Terminal;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Button button_AnalyzeOnly;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.TextBox textBox_BootCyl;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox textBox_BootSec;
		private System.Windows.Forms.TextBox textBox_BootHead;
		private System.Windows.Forms.Button button_BootAnalyze;
		private System.Windows.Forms.CheckBox checkBox_ShowDeletedFiles;
		private System.Windows.Forms.CheckedListBox checkedListBox_DosFiles;
		private System.Windows.Forms.TextBox textBox_CurrentDirectory;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Button button_SaveFreeClusters;
	}
}

