using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowForm
{
    public partial class FrmMessageBox : Form
    {
        public FrmMessageBox()
        {
            InitializeComponent();
        }

        private void btnShowMes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Message is sent from the app");
        }

        private void btnMessageWTitel_Click(object sender, EventArgs e)

        {
            if (MessageBox.Show("Are you sure", "Confirmation", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                MessageBox.Show("You chose ok, the screen will be red");
                this.BackColor = Color.Red;
            }
            else { 
                MessageBox.Show("You chose cancel,the screen will be black");
                this.BackColor= Color.Black;
            };
        }

        private void CheckBox_Click(object sender, EventArgs e)
        {
            Form Open = new Groups();
            Open.ShowDialog();
        }
    }
}
