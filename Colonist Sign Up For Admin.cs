using ComponentFactory.Krypton.Toolkit;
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


namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Colonist_Sign_Up_For_Admin : KryptonForm
    {
        // Declare SQL-related variables
        SqlCommand cmd;          // Used to execute SQL queries
        SqlDataAdapter da;         // Used to fill a DataSet or DataTable from the database
        SqlDataReader reader;      // Used to read data from the database in a forward-only manner

        

        // Initialize the SQL connection with connection string
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");

        // Declare variables for form field inputs
        string cid, fn, mn, sn, cs, cn, gen, ea, d, q, un, pw; // Represent Colonist details
        DateTime dob;                                          // Date of birth variable


        public Colonist_Sign_Up_For_Admin()
        {
            // Initialize components (GUI elements)
            InitializeComponent();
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

       
        // Event handler for the 'Back' button click
        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();
        }


        // Method to fetch the list of colonists and display them in the DataGridView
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
                    krypton_dgv_colonist_admin.DataSource = dt; // Bind the data to the DataGridView
                    krypton_dgv_colonist_admin.Refresh(); // Refresh the DataGridView to display the updated data
                }

            }
        }


        // Method to clear the input fields on the form
        private void ClearData() 
        {
            krypton_txt_first_name.Text = "";
            krypton_txt_middle_name.Text = "";
            krypton_txt_sur_name.Text = "";
            krypton_cmb_civil_status.Text = "";
            krypton_txt_contact_no.Text = "";
            krypton_dtp_dob.Value = DateTime.Now;
            krypton_dtp_dob.Checked = false;
            krypton_cmb_gen.Text = "";
            krypton_txt_earth_address.Text = "";
            krypton_txt_dependent.Text = "";
            krypton_txt_qualification.Text = "";
            krypton_txt_user_name.Text = "";
            krypton_txt_password.Text = "";
        }

        private void Colonist_Sign_Up_For_Admin_Load(object sender, EventArgs e)
        {
            colonistlist();
        }

        private void krypton_btn_add_colonist_admin_Click(object sender, EventArgs e)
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
            if (string.IsNullOrWhiteSpace(fn) || string.IsNullOrWhiteSpace(sn) || string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(cn) || 
                string.IsNullOrWhiteSpace(ea) || string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(pw))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                // Open SQL connection
                con.Open();

                // Insert query to save user input in database
                string save = "INSERT INTO Colonist_Sign_Up (First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password)" +
                    "VALUES (@fn, @mn, @sn, @cs, @cn, @dob, @gen, @ea, @d, @q, @un, @pw)";
                cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@fn", fn);
                cmd.Parameters.AddWithValue("@mn", mn);
                cmd.Parameters.AddWithValue("@sn", sn);
                cmd.Parameters.AddWithValue("@cs", cs);
                cmd.Parameters.AddWithValue("@cn", cn);
                cmd.Parameters.AddWithValue("@gen", gen);
                cmd.Parameters.AddWithValue("@ea", ea);
                cmd.Parameters.AddWithValue("@d", d);
                cmd.Parameters.AddWithValue("@q", q);
                cmd.Parameters.AddWithValue("@dob", dob);
                cmd.Parameters.AddWithValue("@un", un);
                cmd.Parameters.AddWithValue("@pw", pw);

                // Execute query and display success message
                cmd.ExecuteNonQuery();
                colonistlist();
                MessageBox.Show("Inserted successfully!");
                // Close the SQL connection
                con.Close();
            }
            catch (Exception ex)
            {
                // Display error message in case of failure
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
            colonistlist();
        }

        private void krypton_btn_update_colonist_admin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate if Colonist ID is entered in the search text box
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Colonist ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Convert Colonist ID to integer
                int colonistID;
                if (!int.TryParse(krypton_txt_search.Text, out colonistID))
                {
                    MessageBox.Show("Invalid Colonist ID. Please enter a valid number.","Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validation for empty fields
                if (string.IsNullOrWhiteSpace(krypton_txt_first_name.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_middle_name.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_sur_name.Text) ||
                    string.IsNullOrWhiteSpace(krypton_cmb_civil_status.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_contact_no.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_dependent.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_qualification.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_earth_address.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_user_name.Text) ||
                    string.IsNullOrWhiteSpace(krypton_txt_password.Text))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open connection
                con.Open();

                // Prepare SQL update query with WHERE clause based on Colonist ID
                using (cmd = new SqlCommand("UPDATE [Colonist_Sign_Up] SET First_Name = @fn, Middle_Name = @mn, Sur_Name = @sn, Civil_Status = @cs, Contact_No = @cn, Date_Of_Birth = @dob, Gender = @gen, Earth_Address = @ea, Dependent = @d, Qualification = @q, User_Name = @un, Password = @pw , WHERE Colonist_ID = @id", con))
                {
                    // Assign parameters from input fields
                    cmd.Parameters.AddWithValue("@fn", krypton_txt_first_name.Text);
                    cmd.Parameters.AddWithValue("@mn", krypton_txt_middle_name.Text);
                    cmd.Parameters.AddWithValue("@sn", krypton_txt_sur_name.Text);
                    cmd.Parameters.AddWithValue("@cs", krypton_cmb_civil_status.Text);
                    cmd.Parameters.AddWithValue("@cn", krypton_txt_contact_no.Text);
                    cmd.Parameters.AddWithValue("@dob", krypton_dtp_dob.Value.Date);
                    cmd.Parameters.AddWithValue("@gen", krypton_cmb_gen.Text); // Gender from combo box
                    cmd.Parameters.AddWithValue("@ea", krypton_txt_earth_address.Text); // Earth Address
                    cmd.Parameters.AddWithValue("@d", krypton_txt_dependent.Text); // Dependent field
                    cmd.Parameters.AddWithValue("@q", krypton_txt_qualification.Text); // Qualification
                    cmd.Parameters.AddWithValue("@un", krypton_txt_user_name.Text); // Username
                    cmd.Parameters.AddWithValue("@pw", krypton_txt_password.Text); // Password

                    // Set Colonist ID for WHERE clause
                    cmd.Parameters.AddWithValue("@id", colonistID);

                    // Execute the update query
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Colonist ID not found. Update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                // Refresh the list after updating
                colonistlist();
            }
            catch (Exception ex)
            {
                // Display an error message if any exception occurs during the database operation
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure the connection is closed
                con.Close();
            }
        }


        private void krypton_btn_delete_colonist_admin_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if search textbox is not empty
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Colonist ID in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Convert Colonist ID to integer
                int cid;
                if (!int.TryParse(krypton_txt_search.Text, out cid))
                {
                    MessageBox.Show("Invalid Colonist ID. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open the connection
                con.Open();

                // Use parameterized query for deletion
                string delete = "DELETE FROM [Colonist_Sign_Up] WHERE [Colonist_ID] = @cid";
                using (cmd = new SqlCommand(delete, con))
                {
                    // Add the Colonist_ID parameter
                    cmd.Parameters.AddWithValue("@cid", cid);

                    // Execute the query and check rows affected
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Delete Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        colonistlist(); // Refresh the list after deletion
                    }
                    else
                    {
                        MessageBox.Show("Colonist ID not found. Deletion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                // Display an error message if any exception occurs during the database operation
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure the connection is closed
                con.Close();
            }
        }

        private void krypton_btn_clear_colonist_admin_Click(object sender, EventArgs e)
        {
            ClearData();
        }


        private void krypton_txt_search_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                // Get the value entered in the search text box
                string value = krypton_txt_search.Text;

                // Open the SQL connection to the database
                con.Open();

                // Query to search for the Colonist details using the Colonist_ID
                string query = "SELECT * FROM Colonist_Sign_Up WHERE Colonist_ID ='"+ value +"'";

                // Create a SQL command using the query and connection
                SqlCommand cmd = new SqlCommand(query, con);

                // Execute the command (non-query execution not necessary in SELECT, but included for structure)
                cmd.ExecuteNonQuery();

                // Read the results from the query execution
                SqlDataReader reader = cmd.ExecuteReader();

                // If a matching record is found, fill the form fields with the colonist's information
                if (reader.Read())
                {
                    // Populate form fields with the retrieved values from the database
                    krypton_txt_colonist_ID.Text = reader["Colonist_ID"].ToString();
                    krypton_txt_first_name.Text = reader["First_Name"].ToString();
                    krypton_txt_middle_name.Text = reader["Middle_Name"].ToString();
                    krypton_txt_sur_name.Text = reader["Sur_Name"].ToString();
                    krypton_cmb_civil_status.Text = reader["Civil_Status"].ToString();
                    krypton_txt_contact_no.Text = reader["Contact_No"].ToString();
                    krypton_dtp_dob.Text = reader["Date_Of_Birth"].ToString();
                    krypton_cmb_gen.Text = reader["Gender"].ToString();
                    krypton_txt_earth_address.Text = reader["Earth_Address"].ToString();
                    krypton_txt_dependent.Text = reader["Dependent"].ToString();
                    krypton_txt_qualification.Text = reader["Qualification"].ToString();
                    krypton_txt_user_name.Text = reader["User_Name"].ToString();
                    krypton_txt_password.Text = reader["Password"].ToString();
                }
            }
            catch (Exception ex)
            {
                // Display an error message if any exception occurs during the database operation
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Ensure the SQL connection is closed after the operation
                con.Close();
            }
        }
    }
}
