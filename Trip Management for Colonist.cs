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
    public partial class Trip_for_Colonist : KryptonForm
    {

        SqlCommand cmd;
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");

        String ld, rd, cid;
        int tid;

        public Trip_for_Colonist()
        {
            InitializeComponent();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Colonist_Dashboard cd = new Colonist_Dashboard();   
            cd.Show();
            this.Hide();
        }

        private void krypton_btn_apply_trips_Click(object sender, EventArgs e)
        {
            // Retrieve values from form fields
            cid = krypton_txt_your_colonist_id.Text;

            // Validate if required fields are filled
            if (string.IsNullOrWhiteSpace(cid))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open SQL connection
                con.Open();

                // Insert query to save trip data into the database
                string save = "INSERT INTO Trips_Management (Colonist_ID) VALUES (@cid); SELECT SCOPE_IDENTITY();";
                cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@cid", cid);

                // Execute the query and retrieve the new Trip_ID
                tid = Convert.ToInt32(cmd.ExecuteScalar());
                ShowNewTripsList(tid);
                MessageBox.Show("Inserted successfully!");
                
            }
            catch (Exception ex)
            {
                // Display error message if an exception occurs
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close(); // Close the SQL connection
            }
        }

       
        // Method to fetch and display a list of trips in the DataGridView
        private void ShowNewTripsList(int tid)
        {
            // Establish SQL connection and retrieve data using SqlDataAdapter
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                // Define the query with the parameter
                string query = "SELECT Trip_ID, Launch_Date, Return_Date, Pilot_ID, Colonist_ID FROM Trips_Management WHERE Trip_ID = @tid";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@tid", tid);

                // Use SqlDataAdapter to execute the command
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable(); // Create a DataTable to store the retrieved data
                    da.Fill(dt); // Fill the DataTable with data from the query
                    krypton_dgv_trips.DataSource = dt; // Bind data to the DataGridView control
                    krypton_dgv_trips.Refresh();       // Refresh DataGridView to display updated data
                }
            }
        }
    }
}
