using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
    public partial class Login_Form_For_Colonist : KryptonForm
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        string cid, un, pw;

        public Login_Form_For_Colonist()
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");
            krypton_txt_password.Text = "";
            krypton_txt_password.PasswordChar = '*';
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Login_Selection_Page lsp = new Login_Selection_Page();
            lsp.Show();
            this.Hide();
        }

        private void krypton_btn_login_Click(object sender, EventArgs e)
        {
            cid = krypton_txt_colonist_ID.Text;
            un = krypton_txt_user_name.Text;
            pw = krypton_txt_password.Text;

            if (string.IsNullOrWhiteSpace(cid) || string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(pw))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                con.Open();

                // Parameterized Sql query 
                SqlCommand cmd = new SqlCommand("SELECT * FROM Colonist_Sign_Up WHERE Colonist_ID = @cid AND User_Name = @un AND Password = @pw", con);
                cmd.Parameters.AddWithValue("@cid", krypton_txt_colonist_ID.Text);
                cmd.Parameters.AddWithValue("@un", krypton_txt_user_name.Text);
                cmd.Parameters.AddWithValue("@pw", krypton_txt_password.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                con.Close();

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Login Success!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    Colonist_Dashboard cd = new Colonist_Dashboard();
                    cd.Show();
                }
                else
                {
                    MessageBox.Show("Invalid Colonist ID, Username, or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    krypton_txt_colonist_ID.Text = "";
                    krypton_txt_user_name.Text = "";
                    krypton_txt_password.Text = "";
                }
            }
        }



        private void krypton_btn_clear_Click(object sender, EventArgs e)
        {
            krypton_txt_colonist_ID.Text = "";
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

        
    
    }
}
