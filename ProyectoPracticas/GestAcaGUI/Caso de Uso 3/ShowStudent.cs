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
    public partial class ShowStudent : BaseForm
    {
        public ShowStudent() : base()
        {
            InitializeComponent();
        }

        public ShowStudent(IGestAcaService service) : base(service)
        {
            InitializeComponent();
        }
    }
}
