using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class colonist_sign_up : KryptonForm
    {
        // Declare SQL connection, command, and data adapter
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        // Declare variables to store user input
        string fn, mn, sn, cs, cn, gen, ea, d, q, un, pw, cid;
        DateTime dob;

        public colonist_sign_up()
        {
            InitializeComponent();
            // Initialize SQL connection with connection string
            con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");
            krypton_txt_password.Text = "";
            krypton_txt_password.PasswordChar = '*';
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
        

        private void krypton_btn_b_Click(object sender, EventArgs e)
        {
            Login_Selection_Page lsp = new Login_Selection_Page();
            lsp.Show();
            this.Hide();
        }


        private void lbl_colonist_login_Click(object sender, EventArgs e)
        {
            // Open the login form for colonist and hide the current form
            Login_Form_For_Colonist lffc = new Login_Form_For_Colonist();
            lffc.Show();
            this.Hide();
        }


        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            // Open the login selection page and hide the current form
            Login_Selection_Page lsp = new Login_Selection_Page();
            lsp.Show();
            this.Hide();
        }


        // Method to fetch and display the newly added colonist's details
        private void ShowNewColonistDetails(int cid)
        {
            string querySelect = "SELECT Colonist_ID, First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password " +
                                 "FROM Colonist_Sign_Up WHERE Colonist_ID = @cid";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(querySelect, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@cid", cid);

                    DataTable dt = new DataTable();       // Create a DataTable to store the data
                    da.Fill(dt);                          // Fill the DataTable with data
                    krypton_dgv_colonist.DataSource = dt; // Bind the data to the DataGridView
                    krypton_dgv_colonist.Refresh();       // Refresh the DataGridView to display the updated data
                }
            }
        }


        private void ClearData()
        {
            krypton_txt_first_name.Text = "";
            krypton_txt_middle_name.Text = "";
            krypton_txt_sur_name.Text = "";
            krypton_cmb_civil_status.Text = "";
            krypton_txt_contact_no.Text = "";
            krypton_cmb_gen.Text = "";
            krypton_txt_earth_address.Text = "";
            krypton_txt_dependent.Text = "";
            krypton_txt_qualification.Text = "";
            krypton_dtp_dob.Value = DateTime.Now;
            krypton_dtp_dob.Checked = false;
            krypton_txt_user_name.Text = "";
            krypton_txt_password.Text = "";
        }


        private void colonistlist()
        {
            // Query to fetch colonist details from the database
            string query = "SELECT Colonist_ID, First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password FROM Colonist_Sign_Up";

            // Use a new SQL connection and SqlDataAdapter to fetch the data
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable(); // Create a DataTable to store the data
                    da.Fill(dt); // Fill the DataTable with data
                    krypton_dgv_colonist.DataSource = dt; // Bind the data to the DataGridView
                    krypton_dgv_colonist.Refresh(); // Refresh the DataGridView to display the updated data
                }

            }
        }


        private void krypton_btn_signup_Click(object sender, EventArgs e)
        {
            // Retrieve user input from form fields
            fn = krypton_txt_first_name.Text;
            mn = krypton_txt_middle_name.Text;
            sn = krypton_txt_sur_name.Text;
            cs = krypton_cmb_civil_status.Text;
            cn = krypton_txt_contact_no.Text;
            gen = krypton_cmb_gen.Text;
            ea = krypton_txt_earth_address.Text;
            d = krypton_txt_dependent.Text;
            q = krypton_txt_qualification.Text;
            dob = krypton_dtp_dob.Value.Date;
            un = krypton_txt_user_name.Text;
            pw = krypton_txt_password.Text;

            // Check if required fields are filled
            if (string.IsNullOrWhiteSpace(fn) || string.IsNullOrWhiteSpace(sn) || string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(cn) || string.IsNullOrWhiteSpace(ea) || string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(pw))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                // Open SQL connection
                con.Open();

                // Assuming you have TextBoxes for each input field in the form
                string save = "INSERT INTO Colonist_Sign_Up (First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password) " +
                                     "VALUES (@fn, @mn, @sn, @cs, @cn, @dob, @gen, @ea, @d, @q, @un, @un);" +
                                     "SELECT SCOPE_IDENTITY();"; // This will return the ID of the last inserted row

                using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(save, con))
                    {
                        // Adding parameters from form input
                        cmd.Parameters.AddWithValue("@fn", krypton_txt_first_name.Text);
                        cmd.Parameters.AddWithValue("@mn", krypton_txt_middle_name.Text);
                        cmd.Parameters.AddWithValue("@sn", krypton_txt_sur_name.Text);
                        cmd.Parameters.AddWithValue("@cs", krypton_cmb_civil_status.Text);
                        cmd.Parameters.AddWithValue("@cn", krypton_txt_contact_no.Text);
                        cmd.Parameters.AddWithValue("@gen", krypton_cmb_gen.Text);
                        cmd.Parameters.AddWithValue("@ea", krypton_txt_earth_address.Text);
                        cmd.Parameters.AddWithValue("@d", krypton_txt_dependent.Text);
                        cmd.Parameters.AddWithValue("@q", krypton_txt_qualification.Text);
                        cmd.Parameters.AddWithValue("@dob", krypton_dtp_dob.Value);
                        cmd.Parameters.AddWithValue("@un", krypton_txt_user_name.Text);
                        cmd.Parameters.AddWithValue("@pw", krypton_txt_password.Text);

                        // Execute the command and get the new Colonist_ID
                        int newColonistId = Convert.ToInt32(cmd.ExecuteScalar());
                        
                        // Now, fetch the new colonist record and display in the DataGridView
                        ShowNewColonistDetails(newColonistId);
                        MessageBox.Show("Inserted successfully!");
                    }
                }
                // Close the SQL connection
                con.Close();
            }
            catch (Exception ex)
            {
                // Display error message in case of failure
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
            ClearData();
        }
    }
}
