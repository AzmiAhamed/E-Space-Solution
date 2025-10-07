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

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Pilot_Sign_Up : KryptonForm
    {
        SqlConnection con;
        SqlCommand cmd;
        string fn, gen, q, un, pw;
        DateTime dob;


        public Pilot_Sign_Up()
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");
            krypton_txt_password.Text = "";
            krypton_txt_password.PasswordChar = '*';
        }


        private void ShowNewPilotDetails(int pid)
        {
            string querySelect = "SELECT Pilot_ID, Full_Name, Gender, Date_Of_Birth, Qualification, User_Name, Password " +
                                 "FROM Colonist_Sign_Up WHERE Pilot_ID = @pid";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(querySelect, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@pid", pid);

                    DataTable dt = new DataTable(); // Create a DataTable to store the data
                    da.Fill(dt); // Fill the DataTable with data
                    krypton_dgv_pilot.DataSource = dt; // Bind the data to the DataGridView
                    krypton_dgv_pilot.Refresh(); // Refresh the DataGridView to display the updated data
                }
            }
        }


        private void PilotList()
        {
            // Query to retrieve pilot data
            string query = "SELECT Pilot_ID, Full_Name, Gender, Date_Of_Birth, Qualification, User_Name, Password FROM Pilot_Sign_Up";

            // Establish SQL connection and execute query
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();         // Create table to hold data
                    da.Fill(dt);                            // Fill data table with results
                    krypton_dgv_pilot.DataSource = dt; // Bind data to DataGridView
                    krypton_dgv_pilot.Refresh();       // Refresh view to show data
                }
            }
        }
        private void ClearData() 
        {
            krypton_txt_full_name.Text = "";
            krypton_cmb_gen.Text = "";
            krypton_dtp_dob.Value = DateTime.Now;
            krypton_dtp_dob.Checked = false;
            krypton_txt_qualification.Text = "";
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

        private void krypton_btn_clear_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Login_Selection_Page lsp = new Login_Selection_Page();
            lsp.Show();
            this.Hide();
        }

        private void krypton_btn_signup_Click(object sender, EventArgs e)
        {
            fn = krypton_txt_full_name.Text;
            gen = krypton_cmb_gen.Text;
            dob = krypton_dtp_dob.Value.Date;
            q = krypton_txt_qualification.Text;
            un = krypton_txt_user_name.Text;
            pw = krypton_txt_password.Text;

            if (string.IsNullOrWhiteSpace(fn) || string.IsNullOrWhiteSpace(gen) || string.IsNullOrWhiteSpace(q) || string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(pw))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                con.Open();
                string save = "INSERT INTO Pilot_Sign_Up (Full_Name, Gender, Date_Of_Birth, Qualification, User_Name, Password) VALUES (@fn, @gen, @dob, @q, @un, @pw)  SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(save, con);
                {
                    cmd.Parameters.AddWithValue("@fn", fn);
                    cmd.Parameters.AddWithValue("@gen", gen);
                    cmd.Parameters.AddWithValue("@dob", dob);
                    cmd.Parameters.AddWithValue("@q", q);
                    cmd.Parameters.AddWithValue("@un", un);
                    cmd.Parameters.AddWithValue("@pw", pw);
                    // Execute the command and get the new Colonist_ID
                    int newPilotID = Convert.ToInt32(cmd.ExecuteScalar());
                    
                    // Now, fetch the new colonist record and display in the DataGridView
                    ShowNewPilotDetails(newPilotID);
                    MessageBox.Show("Inserted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
            ClearData();
        }
    }
}
