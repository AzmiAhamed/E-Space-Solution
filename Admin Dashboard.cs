using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace E_Space_Solution_Azmi_Ahamed
{
    public partial class Admin_Dashboard : KryptonForm
    {
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Login_Form_For_Admin lffa = new Login_Form_For_Admin();
            lffa.Show();
            this.Hide();
        }

        private void lbl_colony_house_Click(object sender, EventArgs e)
        {
            Colony_House_Management_admin chsua = new Colony_House_Management_admin();
            chsua.Show();
            this.Hide();
        }

        private void lbl_dependent_Click(object sender, EventArgs e)
        {
            Dependent_for_admin dsufa = new Dependent_for_admin();
            dsufa.Show();
            this.Hide();
        }

        private void lbl_pilot_Click(object sender, EventArgs e)
        {
            Pilot_Sign_Up_For_admin psufa = new Pilot_Sign_Up_For_admin();
            psufa.Show();
            this.Hide();
        }

        private void lbl_colonist_Click(object sender, EventArgs e)
        {
            Colonist_Sign_Up_For_Admin csufa = new Colonist_Sign_Up_For_Admin();
            csufa.Show();
            this.Hide();
        }

        private void lbl_ejet_Click(object sender, EventArgs e)
        {
            E_Jet_Management_for_Admin esufa = new E_Jet_Management_for_Admin();
            esufa.Show(); 
            this.Hide();
        }

        private void lbl_trips_Click(object sender, EventArgs e)
        {
            Trips_For_Admin tfa = new Trips_For_Admin();
            tfa.Show();
            this.Hide();
        }

        
        private void lbl_jobs_Click(object sender, EventArgs e)
        {
            Jobs_For_Admin jfa = new Jobs_For_Admin();
            jfa.Show();
            this.Hide();
        }

        private void lbl_job_assignment_Click(object sender, EventArgs e)
        {
            Job_Assignment_for_Admin jafa = new Job_Assignment_for_Admin();
            jafa.Show();
            this.Hide();
        }
    }
}
