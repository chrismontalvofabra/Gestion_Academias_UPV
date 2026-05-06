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
    public partial class SelectTC1 : SelectTCBaseForm
    {
        private AssignTeacher assignTeacher;
        public SelectTC1() : base()
        {
            InitializeComponent();
        }

        public SelectTC1(IGestAcaService service) : base(service)
        {
            InitializeComponent();
            LoadData();
            // Asigna un nuevo manejador
            dataGridView1.SelectionChanged += dataGridView1_Selection;
        }

        public void dataGridView1_Selection(object sender, EventArgs e)
        {
            TaughtCourse selectedTC = GetSelectedTaughtCourse();

            ICollection<Teacher> teachers = selectedTC?.Teachers;
            if (teachers != null)
            {
                if (teachers.Count > 0)
                {
                    if (teachers.Count == 1)
                        lblComment.Text = "El curso ya tiene un profesor asignado (" +
                            selectedTC.Teachers.ElementAt(0) + ")";
                    if (teachers.Count == 2)
                        lblComment.Text = "El curso ya tiene dos profesores asignados ("
                            + selectedTC.Teachers.ElementAt(0) + ", " + selectedTC.Teachers.ElementAt(1) + ")";
                    if (teachers.Count > 2)
                        lblComment.Text = "El curso ya tiene varios profesores asignados ("
                            + selectedTC.Teachers.ElementAt(0) + ", " + selectedTC.Teachers.ElementAt(1) + "...)";
                }
                else
                {
                    lblComment.Text = "No hay profesor asignado";
                }
            }
            else
            {
                lblComment.Text = "No hay profesor asignado";
            }

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            TaughtCourse selectedTC = GetSelectedTaughtCourse();
            this.assignTeacher = new AssignTeacher(selectedTC, service);
            this.assignTeacher.ShowDialog();
            LoadData();
        }
    }
}