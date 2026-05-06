using GestAca.Entities;
using GestAca.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestAcaGUI
{
    public partial class GestAcaApp : BaseForm
    {
        private SelectTC1 selectTC1;
        private SelectTC2 selectTC2;
        private SelectTC3 selectTC3;
        private SelectTC4 selectTC4;

        public GestAcaApp(IGestAcaService service) : base(service)
        {
            InitializeComponent();
            this.selectTC2 = new SelectTC2(service);
            this.selectTC1 = new SelectTC1(service);
            this.selectTC4 = new SelectTC4(service);
            this.selectTC3 = new SelectTC3(service);
        }

        private void GestAcaAPP_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.selectTC1.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.selectTC2.ShowDialog();
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.selectTC3.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.selectTC4.ShowDialog();
        }
    }
}
