using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Супер_калькулятор
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "4";

        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "5";

        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "6";

        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "7";

        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "8";

        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox_Tablo.Text += "9";

        }

        private void button_0_Click(object sender, EventArgs e)
        {
            if (textBox_Tablo.Text == "0")
            {
                textBox_Tablo.Text = "0";
            }
            else
            {
                textBox_Tablo.Text += "0";
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (!textBox_Tablo.Text.Contains("."))
            {
                textBox_Tablo.Text += ".";
            }
           
        }
    }
}
