using GestAca.Entities;
using GestAca.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestAcaGUI
{
    public partial class SelectTC3 : BaseForm
    {
        private FindStudent findStudent;
        private string dni;

        public SelectTC3() : base()
        {
            InitializeComponent();
        }

        public SelectTC3(IGestAcaService service) : base(service)
        {
            InitializeComponent();
        }

        public SelectTC3(IGestAcaService service, string dni) : base(service)
        {
            InitializeComponent();
            this.dni = dni;
        }

        //Cada vez que se cierra y se vuelva a mostrar el formulario refresca la Información con LoadData()
        private void SelectTC3_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        protected TaughtCourse GetSelectedTaughtCourse()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                BindingList<object> list = (BindingList<object>)taughtCourseBindingSource.DataSource;
                int selectedIndex = dataGridView1.SelectedRows[0].Index;
                object o = list[selectedIndex].GetType().GetProperty("ds_Id").GetValue(list[selectedIndex]);
                return service.FindTaughtCourseById((int)o);
            }
            return null;
        }

        private void courseComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Course course = (Course) courseComboBox.SelectedItem;

            //Muestra los cursos a impartir filtrados por tipo de curso
            BindingList<object> bindinglist = new BindingList<object>();
            foreach (TaughtCourse tC in service.FindUpcomingTaughtCourses())
            {
                if (tC.Course.Name == course.Name)
                {
                    bindinglist.Add(new
                    {
                        ds_Id = tC.Id,
                        ds_StartDate = tC.StartDateTime,
                        ds_EndDate = tC.EndDate,
                        ds_TeachingDay = tC.TeachingDay,
                        ds_SessionDuration = tC.SessionDuration,
                        ds_Quotas = tC.Quotas,
                        ds_TotalPrice = tC.TotalPrice,
                        ds_Description = tC.Course.Description
                    });
                }
            }
            taughtCourseBindingSource.DataSource = bindinglist;
        }

        public void LoadData()
        {
            lblComment.Text = (this.dni == null || this.dni == "") ? "" : "Registrarse con DNI: " + this.dni;
            btnSelect.Enabled = dataGridView1.SelectedRows.Count <= 0;
            ICollection<Course> courseList = service.FindAllCourses();
            courseComboBox.Items.Clear();
            foreach (Course course in courseList)
                courseComboBox.Items.Add(course);
            courseComboBox.SelectedIndex = -1;
            courseComboBox.ResetText();

            //Por defecto la tabla muestra todos los cursos
            ICollection<TaughtCourse> taughtCourseList = service.FindUpcomingTaughtCourses();
            BindingList<object> bindinglist = new BindingList<object>();
            foreach (TaughtCourse tC in taughtCourseList)
                bindinglist.Add(new
                {
                    ds_Id = tC.Id,
                    ds_StartDate = tC.StartDateTime,
                    ds_EndDate = tC.EndDate,
                    ds_TeachingDay = tC.TeachingDay,
                    ds_SessionDuration = tC.SessionDuration,
                    ds_Quotas = tC.Quotas,
                    ds_TotalPrice = tC.TotalPrice,
                    ds_Description = tC.Course.Description
                });
            taughtCourseBindingSource.DataSource = bindinglist;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (this.dni == null || this.dni == "") 
            {
                TaughtCourse selectedTaughtCourse = GetSelectedTaughtCourse();
                this.findStudent = new FindStudent(service, selectedTaughtCourse, this);
                this.findStudent.ShowDialog();
            } 
            else
            {
                TaughtCourse selectedTaughtCourse = GetSelectedTaughtCourse();
                Classroom classroom = selectedTaughtCourse?.Classroom;
                if (classroom != null && selectedTaughtCourse.Enrollments.Count < classroom.MaxCapacity)
                {
                    if (selectedTaughtCourse.IsEnrolled(service.FindStudentByDNI(this.dni))){
                        DialogResult answer1 = MessageBox.Show(this,
                        "Ya estás inscrito en este curso",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    }
                    else
                    {
                        Enrollment enrollment = new Enrollment(DateTime.Now, true,
                        service.FindStudentByDNI(this.dni), selectedTaughtCourse);
                        service.AddEnrollment(enrollment);
                        DialogResult answer = MessageBox.Show(this,
                            "El estudiante con DNI: " + this.dni + ", se ha inscrito correctamente en el curso de " +
                            selectedTaughtCourse.Course.Name + " [" + selectedTaughtCourse.Id + "]",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        this.Close();
                    }
                }
                else
                {
                    DialogResult answer = MessageBox.Show(this,
                        "No quedan plazas para este curso. Escoja otro",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Borrar COMMIT y poner en interfaz principal
            service.Commit();
            //
            this.dni = "";
            this.Close();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
                btnSelect.Enabled = dataGridView1.SelectedRows.Count > 0;
        }

        //
        //  TEST BUTTONS
        //

        private void btnInitialize_Click(object sender, EventArgs e)
        {
            service.DBInitialization();
            LoadData();
        }

        private void btnPrintBD_Click(object sender, EventArgs e)
        {
            service.PrintSampleDB();
        }

        private void btnEraseBD_Click(object sender, EventArgs e)
        {
            service.RemoveAllData();
            LoadData();
        }
    }
}