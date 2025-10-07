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
    public partial class Pilot_Dashboard : KryptonForm
    {
        public Pilot_Dashboard()
        {
            InitializeComponent();
        }

        private void krypton_btn_back_Click(object sender, EventArgs e)
        {
            Login_Form_For_Pilot lffp = new Login_Form_For_Pilot();
            lffp.Show();
            this.Hide();
        }

        private void lbl_ejet_Click(object sender, EventArgs e)
        {
            E_Jet_for_Pilot ejfp = new E_Jet_for_Pilot();
            ejfp.Show();
            this.Hide();
        }

        private void lbl_trips_Click(object sender, EventArgs e)
        {
            Trips_for_Pilot tfp = new Trips_for_Pilot();
            tfp.Show();
            this.Hide();
        }
    }
}
