using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox4.Text = textBox3.Text;
        }

        private void CopyOnEnter(object sender, EventArgs e)
        {
            textBox4.Text = textBox3.Text;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            textBox4.Text = textBox3.Text;
            label1.Text = textBox4.Text;

        }

        private void Hold_Input(object sender, MouseEventArgs e)
        {

            if (textBox3.Enabled == true)
            {
                textBox3.Enabled = false;
            }
            else
            {
                textBox3.Enabled = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox3.Visible == true)
            {

                textBox3.Visible = false;

            }
            else
            {
                textBox3.Visible = true;

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox3.BackColor == Color.Red)
            {

                textBox3.BackColor = Color.White;

            }
            else
            {

                textBox3.BackColor = Color.Red;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Beige;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Text = "test";

        }

        private void button9_Click(object sender, EventArgs e)
        {
            label1.Text = "Test";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label1.Text = "Production";
            button9.Enabled = false;

        }

        private void button5_MouseDown(object sender, MouseEventArgs e)
        {
            button5.BackColor = Color.Blue;

        }

        private void OnHover(object sender, EventArgs e)
        {
            button5.BackColor = Color.BlueViolet;
        }

        private void brnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
