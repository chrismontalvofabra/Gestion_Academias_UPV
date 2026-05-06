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

namespace GestAcaGUIAnd
{
    public partial class GestAcaFormBase : Form
    {
        protected IGestAcaService service;
        public GestAcaFormBase()
        {
            InitializeComponent();
        }

        public GestAcaFormBase(IGestAcaService service) : this()
        {
                this.service = service;
        }
    }
}
