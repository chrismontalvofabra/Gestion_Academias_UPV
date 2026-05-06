using GestAca.Services;
using System;
using System.Windows.Forms;


namespace GestAcaGUIAnd
{
    public partial class GestAcaApp : GestAcaFormBase
    {
        private AsignarProfe asignarProfe;
        public GestAcaApp(IGestAcaService service) : base(service)
        {
            InitializeComponent();
            asignarProfe = new AsignarProfe(service);
        }

        private void GestAcaApp_Load(object sender, EventArgs e)
        {
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            asignarProfe.ShowDialog();
        }

        private void Button3_Click(object sender, EventArgs e)
        {

        }
    }
}
