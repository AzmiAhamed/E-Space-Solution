using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Job_Assignment_For_Admin : Form
    {
        public Job_Assignment_For_Admin()
        {
            InitializeComponent();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();
        }
    }
}
