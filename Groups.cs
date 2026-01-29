using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowForm
{
    public partial class Groups : Form
    {
        public Groups()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            button1.Enabled = chkAgree.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(chkAgree.Checked.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"First check box: {radioButton1.Checked.ToString()}" +
                $"\nSecond check box:{radioButton2.Checked.ToString()}" + 
                $"\nThird check box: {radioButton3.Checked.ToString()}");
            

        }

        private void button3_Click(object sender, EventArgs e)
        {
            radioButton4.Select();
            gbBox1.Enabled = false;
        }
    }
}
