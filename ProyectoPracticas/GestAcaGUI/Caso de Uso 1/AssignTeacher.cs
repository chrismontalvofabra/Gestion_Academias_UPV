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
    public partial class AssignTeacher : BaseForm
    {
        protected IList<Teacher> teachers;
        protected TaughtCourse taughtCourse;
        public AssignTeacher() : base()
        {
            InitializeComponent();
        }

        public AssignTeacher(TaughtCourse taughtCourse, IGestAcaService service) : base(service)
        {
            InitializeComponent();
            this.taughtCourse = taughtCourse;
            this.teachers = new List<Teacher>();
        }

        private void AssignTeacher_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            btnAssign.Enabled = listView1.SelectedItems.Count > 0;
            this.teachers.Clear();

            //Carga las profesores de bases de datos ya filtrados
            foreach (Teacher teacher in service.FindCompatibleTeachers(taughtCourse))
                    teachers.Add(teacher);
            foreach (Teacher teacher in teachers)
                listView1.Items.Add(teacher.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            Teacher assignedTeacher = teachers[listView1.SelectedIndices[0]];
            taughtCourse.AssignTeacher(assignedTeacher);
            service.Commit();
            DialogResult answer = MessageBox.Show(this,
                        "El Profesor: " + assignedTeacher.Name + ", se ha asignado correctamente al curso de " 
                        + taughtCourse.Course.Name + " [" + taughtCourse.Id + "]",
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