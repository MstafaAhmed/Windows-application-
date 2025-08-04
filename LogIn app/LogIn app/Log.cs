using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace LogIn_app
{
    public partial class Log : Form
    {
        public Log()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            logging();
        }
        private void logging()
        {

            string id = inputID.Text;
            string pass = inputPass.Text;

            if (id == "123" && pass == "12345")
            {
                this.Hide();
                Logged L1 = new Logged();
                L1.Show();

            }
            else
            {
                MessageBox.Show("Invalid password or id");

                inputID.Text = "";
                inputPass.Text = "";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            inputID.Text = "";
            inputPass.Text = "";

        }

        private void inputPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                logging();
            }

        }
    }
}
