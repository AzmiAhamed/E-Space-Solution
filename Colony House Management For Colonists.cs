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
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Colony_House_Management_For_Colonists : KryptonForm
    {
        SqlConnection con;
        SqlCommand cmd;
        string  nor, sf, cid;
        int cln;

        public Colony_House_Management_For_Colonists()
        {
            InitializeComponent();
            con = new SqlConnection(@"Data Source=DESKTOP-6D86QJS\SQLEXPRESS01;Initial Catalog=""E - space"";Integrated Security=True;");
        }


        private void ShowNewColonyhouseDetails(int cln)
        {
            string querySelect = "SELECT Colony_Lot_No ,Square_Feet, No_Of_Rooms, Colonist_ID " +
                                 "FROM Colony_House_Management WHERE Colony_Lot_No = @cln";

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-6D86QJS\\SQLEXPRESS01;Initial Catalog=\"E - space\";Integrated Security=True;Encrypt=False"))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(querySelect, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@cln", cln);

                    DataTable dt = new DataTable();                 // Create a DataTable to store the data
                    da.Fill(dt);                                    // Fill the DataTable with data
                    krypton_dgv_colony_house_admin.DataSource = dt; // Bind the data to the DataGridView
                    krypton_dgv_colony_house_admin.Refresh();       // Refresh the DataGridView to display the updated data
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

        private void krypton_btn_assign_colony_house_admin_Click(object sender, EventArgs e)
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
                string save = "INSERT INTO Colony_House_Management (Square_Feet, No_Of_Rooms, Colonist_ID) VALUES (@sf,@nor,@cid)" + "SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(save, con);
                cmd.Parameters.AddWithValue("@sf", sf);
                cmd.Parameters.AddWithValue("@nor", nor);
                cmd.Parameters.AddWithValue("@cid", cid);
                cmd.ExecuteNonQuery();
                int newColonyno = Convert.ToInt32(cmd.ExecuteScalar());
                MessageBox.Show("Inserted successfully!");
                ShowNewColonyhouseDetails(newColonyno);
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
            ClearData();

        }

        private void krypton_btn_clear_colony_house_admin_Click(object sender, EventArgs e)
        {
            ClearData();
        }



        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Colonist_Dashboard cd = new Colonist_Dashboard();
            cd.Show();
            this.Hide();
        }
    }
}
