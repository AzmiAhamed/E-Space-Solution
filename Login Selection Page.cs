using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Login_Selection_Page : KryptonForm
    {
        public Login_Selection_Page()
        {
            InitializeComponent();
        }

        private void krypton_btn_admin_Click(object sender, EventArgs e)
        {
            Login_Form_For_Admin lffa = new Login_Form_For_Admin();
            lffa.Show();
            this.Hide();
        }

        private void krypton_btn_pilot_Click(object sender, EventArgs e)
        {
            Login_Form_For_Pilot lffp = new  Login_Form_For_Pilot();
            lffp.Show();
            this.Hide();
        }

        private void krypton_btn_colonist_Click(object sender, EventArgs e)
        {
           Login_Form_For_Colonist lffc = new Login_Form_For_Colonist();
            lffc.Show();
            this.Hide();
        }

        private void lbl_colonist_sign_up_Click(object sender, EventArgs e)
        {
            colonist_sign_up csu = new colonist_sign_up();
            this.Hide();
            csu.Show();
        }

        
        private void lbl_pilot_sign_up_Click(object sender, EventArgs e)
        {
            Pilot_Sign_Up psu = new Pilot_Sign_Up();
            psu.Show();
            this.Hide();
        }
    }
}
