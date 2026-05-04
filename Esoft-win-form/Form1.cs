using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Esoft_win_form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            txtName.Text = "Button Click Event";
        }

        private void btnOk_MouseEnter(object sender, EventArgs e)
        {
            txtName.Text = "Doom";
        }

        private void btnOk_MouseLeave(object sender, EventArgs e)
        {
            txtName.Text = null;
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            if (button1.Left < 400)
                button1.Left += 50;
            else
                button1.Left -= 50;
            if (button1.Top < 20)
                button1.Top += 30;
            else
                button1.Top -= 30;
        }
    }
}
