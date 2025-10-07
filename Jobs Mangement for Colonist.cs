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
    public partial class Jobs_for_Colonist : KryptonForm
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;Encrypt=False");
        SqlCommand cmd;
        SqlDataAdapter da;
        string jt ,cid ; 

        public Jobs_for_Colonist()
        {
            InitializeComponent();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Colonist_Dashboard cd = new Colonist_Dashboard();
            cd.Show();
            this.Hide();
        }

        private void krypton_btn_apply_job_admin_Click(object sender, EventArgs e)
        {
            // Retrieve values from input fields
            jt = krypton_cmb_job_title.Text;
            cid = krypton_txt_your_colonist_id.Text;


            // Validate required fields
            if (string.IsNullOrWhiteSpace(jt))
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Open the database connection
                con.Open();

                // SQL insert command with parameters
                string save = "INSERT INTO Jobs_Management (Job_Title, Colonist_ID) VALUES (@jt, @cid) SELECT SCOPE_IDENTITY();";
                using (cmd = new SqlCommand(save, con))
                {
                    // Assign values to parameters to prevent SQL injection
                    cmd.Parameters.AddWithValue("@jt", jt);
                    cmd.Parameters.AddWithValue("@cid", cid);


                    // Execute the command and show success message
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Inserted successfully!");
                }
            }
            catch (Exception ex)
            {
                // Show error message if the operation fails
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Close the connection, clear form fields, and refresh the job assignment list
                con.Close();
               
                
            }
        }
    }
}
