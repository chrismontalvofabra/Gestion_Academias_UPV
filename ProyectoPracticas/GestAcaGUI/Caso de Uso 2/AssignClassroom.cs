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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestAcaGUI
{
    public partial class AssignClassroom : BaseForm
    {
        protected IList<Classroom> classes;
        protected TaughtCourse taughtCourse;
        public AssignClassroom() : base()
        {
            InitializeComponent();
        }

        public AssignClassroom(TaughtCourse taughtCourse, IGestAcaService service) : base(service)
        {
            InitializeComponent();
            this.Shown += ShowAssignClassroomForm_Shown;
            this.taughtCourse = taughtCourse;
            this.classes = new List<Classroom>();
        }

        //Cada vez que se cierra y se vuelva a mostrar el formulario refresca la Información con LoadData()
        private void ShowAssignClassroomForm_Shown(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            btnAssign.Enabled = listView1.SelectedItems.Count > 0;
            this.classes.Clear();

            //Carga las aulas de bases de datos y las filtra si cumplen los requisitos
            foreach (Classroom classroom in service.FindAllClassrooms())
            {
                if (classroom.FitsScheduling(taughtCourse) &&
                    taughtCourse.Enrollments.Count <= classroom.MaxCapacity)
                    classes.Add(classroom);
            }
            foreach (Classroom classroom in classes)
            {
                listView1.Items.Add(classroom.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            Classroom assignedClass = classes[listView1.SelectedIndices[0]];
            taughtCourse.AssignClassroom(assignedClass);
            service.Commit();
            DialogResult answer = MessageBox.Show(this,
                        "El Aula: " + assignedClass.Name + ", con capacidad: "+assignedClass.MaxCapacity+
                        ", se ha asignado correctamente al curso de " + taughtCourse.Course.Name +
                        " [" + taughtCourse.Id + "]",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            this.Close();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnAssign.Enabled = listView1.SelectedItems.Count > 0;
        }
    }
}