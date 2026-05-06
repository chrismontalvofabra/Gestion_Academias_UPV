using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using GestAca.Services;
using GestAca.Entities;

namespace GestAcaGUIAnd
{
    public partial class AsignarProfe : GestAcaFormBase
    {
        private MirarTC mirarTC;

        public AsignarProfe(IGestAcaService service) : base(service)
        {
            InitializeComponent();
            mirarTC = new MirarTC(service, this);
        }

        public void UpdateSelectedCourse(string courseName)
        {
            ElegidoTC.Text = $"Ha elegido el curso: {courseName}";
        }

        private void verTC_Click(object sender, EventArgs e)
        {
            MirarTC asiForm = new MirarTC(service, this);
            mirarTC.ShowDialog();

        }

        private void verprofebuton_Click(object sender, EventArgs e)
        {

        }

        private void accept_Click(object sender, EventArgs e)
        {
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
