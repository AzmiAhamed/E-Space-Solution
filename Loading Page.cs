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
    public partial class loading_page : KryptonForm
    {
        public loading_page()
        {
            InitializeComponent();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timer.Enabled = true;
            progbar.Increment(2);
            if (progbar.Value == 100)
            {
                timer.Enabled=false;
                Login_Selection_Page login_Selection_Page = new Login_Selection_Page();
                login_Selection_Page.Show();
                this.Hide();
            }
        }

        
    }
}
