using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogIn_app
{
    public partial class Logged : Form
    {
        public Logged()
        {
            InitializeComponent();
        }

        private void btnSet_Click(object sender, EventArgs e)
        {
            lbl.Text = "Hello from Mostafa Ahmed";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            lbl.Text = "Text has been Canceled";
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Hide();
            
                Log log = new Log();
                log.Show();
            
        }
    }
}
