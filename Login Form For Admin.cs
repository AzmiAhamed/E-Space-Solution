using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Login_Form_For_Admin : KryptonForm
    {
        string aid, un, pw;
        public Login_Form_For_Admin()
        {
            InitializeComponent();
            krypton_txt_password.Text = "";
            krypton_txt_password.PasswordChar = '*';
        }

        private void krypton_btn_clear_Click(object sender, EventArgs e)
        {
            krypton_txt_admin_ID.Text = "";
            krypton_txt_user_name.Text = "";
            krypton_txt_password.Text = "";
        }

        private void krypton_btn_show_password_Click(object sender, EventArgs e)
        {
            if (krypton_txt_password.PasswordChar == '*')
            {
                krypton_txt_password.PasswordChar = '\0'; // Reveal Password
                lbl_show_password.Text = "Hide Password";
            }
            else
            {
                krypton_txt_password.PasswordChar = '*'; // Mask Password
                lbl_show_password.Text = "Show Password";
            }
            krypton_txt_password.Focus();
        }

        

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Login_Selection_Page lsp = new Login_Selection_Page();
            lsp.Show();
            this.Hide();
        }

        private void krypton_btn_login_Click(object sender, EventArgs e)
        {
            aid = krypton_txt_admin_ID.Text;
            un = krypton_txt_user_name.Text;
            pw = krypton_txt_password.Text;

            if (string.IsNullOrWhiteSpace(aid) || string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(pw))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            

            else if (aid == "2024" && un == "admin" && pw == "123")
            {
                MessageBox.Show("Login Success!", "Information",MessageBoxButtons.OK, MessageBoxIcon.Information);
                Admin_Dashboard ad = new Admin_Dashboard();
                this.Hide();
                ad.Show();
            }
            else 
            {
                MessageBox.Show("Invalid Colonist ID, Username, or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                krypton_txt_admin_ID.Text = "";
                krypton_txt_user_name.Text = "";
                krypton_txt_password.Text = "";
            }
        }
    }
}
