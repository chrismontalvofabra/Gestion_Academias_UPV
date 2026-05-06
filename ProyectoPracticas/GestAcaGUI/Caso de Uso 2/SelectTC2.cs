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
    public partial class SelectTC2 : SelectTCBaseForm
    {
        private AssignClassroom assignClassroom;
        public SelectTC2() : base()
        {
            InitializeComponent();
        }

        public SelectTC2(IGestAcaService service) : base(service) 
        { 
            InitializeComponent ();
            LoadData();
            // Asigna un nuevo manejador
            dataGridView1.SelectionChanged += dataGridView1_Selection;
        }

        public void dataGridView1_Selection(object sender, EventArgs e)
        {
            TaughtCourse selectedTC = GetSelectedTaughtCourse();
            
            Classroom classroom = selectedTC?.Classroom;
            if (classroom != null)
            {
                lblComment.Text = "El curso ya tiene un aula asignada (" + selectedTC.Classroom.Name + ")";
            } 
            else
            {
                lblComment.Text = "No hay aula asignada";
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            TaughtCourse selectedTC = GetSelectedTaughtCourse();
            this.assignClassroom = new AssignClassroom(selectedTC, service);
            this.assignClassroom.ShowDialog();
            LoadData();
        }
    }
}
