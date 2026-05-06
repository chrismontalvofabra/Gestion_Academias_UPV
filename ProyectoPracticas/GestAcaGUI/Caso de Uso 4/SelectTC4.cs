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
    public partial class SelectTC4 : SelectTCBaseForm
    {
        private StudentsTCInfo studentsTCInfo;
        public SelectTC4() : base()
        {
            InitializeComponent();
        }

        public SelectTC4(IGestAcaService service) : base(service) 
        { 
            InitializeComponent ();
            LoadData();
            // Asigna un nuevo manejador
            dataGridView1.SelectionChanged += dataGridView1_Selection;
        }

        public void dataGridView1_Selection(object sender, EventArgs e)
        {
            TaughtCourse selectedTC = GetSelectedTaughtCourse();
            
            ICollection<Enrollment> enrollments = selectedTC?.Enrollments;
            if (enrollments != null)
            {
                if (enrollments.Count > 0)
                {
                    lblComment.Text = "";
                } else
                {
                    btnSelect.Enabled = false;
                    lblComment.Text = "No hay alumnos inscritos";
                }
                
            } 
            else
            {
                btnSelect.Enabled=false;
                lblComment.Text = "No hay alumnos inscritos";
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            TaughtCourse selectedTC = GetSelectedTaughtCourse();
            this.studentsTCInfo = new StudentsTCInfo(selectedTC.Enrollments, service);
            this.studentsTCInfo.ShowDialog();
            LoadData();
        }
    }
}
