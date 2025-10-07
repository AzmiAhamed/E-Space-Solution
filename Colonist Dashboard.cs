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
    public partial class Colonist_Dashboard : KryptonForm
    {
        public Colonist_Dashboard()
        {
            InitializeComponent();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Login_Form_For_Colonist lffc = new Login_Form_For_Colonist();
            lffc.Show();
            this.Hide();
        }

        private void lbl_dependent_Click(object sender, EventArgs e)
        {
            Dependent_For_Colonist dsufc = new Dependent_For_Colonist();
            dsufc.Show();
            this.Hide();
        }

        private void lbl_job_assignment_Click(object sender, EventArgs e)
        {
            Job_Assignment_for_Colonist jafc = new Job_Assignment_for_Colonist();
            jafc.Show();
            this.Hide();
        }

        private void lbl_colony_house_Click(object sender, EventArgs e)
        {
            Colony_House_Management_For_Colonists chsufc = new Colony_House_Management_For_Colonists();
            chsufc.Show();
            this.Hide();
        }

        private void lbl_trips_Click(object sender, EventArgs e)
        {
            Trip_for_Colonist tfc = new Trip_for_Colonist();
            tfc.Show();
            this.Hide();
        }

        private void lbl_jobs_Click(object sender, EventArgs e)
        {
            Jobs_for_Colonist jdufc = new Jobs_for_Colonist();
            jdufc.Show();
            this.Hide();
        }
    }
}
