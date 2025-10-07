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
using ComponentFactory.Krypton.Toolkit;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Colony_House_Management_admin : KryptonForm
    {
        // Declare SQL objects and variables for database interaction
        SqlCommand cmd;
        SqlDataAdapter da;
        SqlDataReader reader;
        int cln;
        DateTime dob;
        string cid, nor, sf;

        // SQL connection string for the local database
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");

        public Colony_House_Management_admin()
        {
            // Initialize UI components
            InitializeComponent();
        }


        // Back button functionality to navigate to Admin Dashboard
        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Admin_Dashboard ad = new Admin_Dashboard();
            ad.Show();
            this.Hide();
        }


        // Load list of colony houses into DataGridView
        private void colonyhouselist()
        {
            string query = "SELECT  Colony_Lot_No, Colonist_ID, Square_Feet, No_Of_Rooms FROM Colony_House_Management";
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    krypton_dgv_colony_house_admin.DataSource = dt;
                    krypton_dgv_colony_house_admin.Refresh();
                }
            }
        }


        // Load list of colonists into DataGridView
        private void colonistlist()
        {
            string query = "SELECT Colonist_ID, First_Name, Middle_Name, Sur_Name, Civil_Status, Contact_No, Date_Of_Birth, Gender, Earth_Address, Dependent, Qualification, User_Name, Password FROM Colonist_Sign_Up";
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    krypton_dgv_colonist_admin.DataSource = dt;
                    krypton_dgv_colonist_admin.Refresh();
                }
            }
        }


        // Clear form fields
        private void ClearData()
        {
            krypton_txt_squre_feet.Text = "";
            krypton_txt_no_of_room.Text = "";
            krypton_txt_your_colonist_id.Text = "";
        }


        // Add new colony house record to the database
        private void krypton_btn_add_colony_house_admin_Click(object sender, EventArgs e)
        {
            sf = krypton_txt_squre_feet.Text;
            nor = krypton_txt_no_of_room.Text;
            cid = krypton_txt_your_colonist_id.Text;

            if (string.IsNullOrWhiteSpace(sf) || string.IsNullOrWhiteSpace(nor) || string.IsNullOrWhiteSpace(cid))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                con.Open();
                string save = "INSERT INTO Colony_House_Management (Square_Feet, No_Of_Rooms, Colonist_ID) VALUES (@sf,@nor,@cid)";
                SqlCommand cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@sf", sf);
                cmd.Parameters.AddWithValue("@nor", nor);
                cmd.Parameters.AddWithValue("@cid", cid);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted successfully!");
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
            ClearData();
            colonyhouselist();
        }


        // Clear button functionality for colony house form
        private void krypton_btn_clear_colony_house_admin_Click(object sender, EventArgs e)
        {
            ClearData();
        }


        // Update colony house record based on Colony Lot No
        private void krypton_btn_update_colony_house_admin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Colony Lot No. in the search box.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(krypton_txt_search.Text, out cln))
                {
                    MessageBox.Show("Invalid Colony Lot No. Please enter a valid number.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(sf) || string.IsNullOrWhiteSpace(nor) || string.IsNullOrWhiteSpace(cid))
                {
                    MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                con.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE [Colony_House_Management] SET Square_Feet = @sf, No_Of_Rooms = @nor, Colonist_ID = @cid WHERE Colony_Lot_No = @cln", con))
                {
                    cmd.Parameters.AddWithValue("@sf", sf);
                    cmd.Parameters.AddWithValue("@nor", nor);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.Parameters.AddWithValue("@cln", cln);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    MessageBox.Show(rowsAffected > 0 ? "Updated successfully!" : "Colony Lot No not found. Update failed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                colonyhouselist();
                ClearData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }


        private void Colony_House_admin_Load(object sender, EventArgs e)
        {
            // Load colony house and colonist data
            colonyhouselist();
            colonistlist();
        }


        // Delete colony house record based on Colony Lot No
        private void krypton_btn_delete_colony_house_admin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(krypton_txt_search.Text))
                {
                    MessageBox.Show("Please enter a Colony Lot No. in the search box.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(krypton_txt_search.Text, out cln))
                {
                    MessageBox.Show("Invalid Colony Lot No. Please enter a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                con.Open();

                string delete = "DELETE FROM [Colony_House_Sign_Up] WHERE [Colony_Lot_No] = @cln";
                using (SqlCommand cmd = new SqlCommand(delete, con))
                {
                    cmd.Parameters.AddWithValue("@cln", cln);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    MessageBox.Show(rowsAffected > 0 ? "Delete Successfully" : "Colony Lot No. not found. Deletion failed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    colonyhouselist();
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }


        // Search function for colony house by Colony Lot No
        private void krypton_txt_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string value = krypton_txt_search.Text;
                con.Open();

                string query = "SELECT * FROM Colony_House_Management WHERE Colony_lot_no ='" + value + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    krypton_txt_squre_feet.Text = reader["Square_Feet"].ToString();
                    krypton_txt_no_of_room.Text = reader["No_Of_Rooms"].ToString();
                    krypton_txt_your_colonist_id.Text = reader["Colonist_ID"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

    }
}

