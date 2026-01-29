using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowForm
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnShowPart1_Click(object sender, EventArgs e)
        {
            Form frm1 = new Form1();
            frm1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form1 = new Form1();
            form1.ShowDialog();
        }

        private void btnMessageBox_Click(object sender, EventArgs e)
        {
            Form frm1 = new FrmMessageBox();
            frm1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure", "Confirmation", 
                MessageBoxButtons.OKCancel, 
                MessageBoxIcon.Warning) == DialogResult.OK)
            {

                MessageBox.Show("You chose ok");

            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure",
                "Confirmation", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("You chose ok");

            }

        }
    }
}
