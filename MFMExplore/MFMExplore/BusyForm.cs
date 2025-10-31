using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MFMExplore
{
	public partial class BusyForm : Form
	{
		public BusyForm()
		{
			InitializeComponent();
		}

		public void SetStatusText(string text)
		{
			if (this.InvokeRequired)
			{
				this.Invoke(new Action<string>(SetStatusText), new object[] { text });
				return;
			}
			label_Message.Text = text;
		}
	}
}
