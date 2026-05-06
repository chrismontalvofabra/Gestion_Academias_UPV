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
    public partial class SelectTCBaseForm : BaseForm
    {

        public SelectTCBaseForm() : base()
        {
            InitializeComponent();
        }

        public SelectTCBaseForm(IGestAcaService service) : base(service)
        {
            InitializeComponent();
        }

        //Cada vez que se cierra y se vuelva a mostrar el formulario refresca la Información con LoadData()
        private void SelectTCBaseForm_Load(object sender, EventArgs e)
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
            foreach (TaughtCourse tC in service.FindTaughtCoursesByName(course.ToString()))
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

        public void LoadData()
        {
            btnSelect.Enabled = dataGridView1.SelectedRows.Count <= 0;
            ICollection<Course> courseList = service.FindAllCourses();
            courseComboBox.Items.Clear();
            foreach (Course course in courseList)
                courseComboBox.Items.Add(course);
            courseComboBox.SelectedIndex = -1;
            courseComboBox.ResetText();

            //Por defecto la tabla muestra todos los cursos
            ICollection<TaughtCourse> taughtCourseList = service.FindAllTaughtCourses();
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

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Borrar COMMIT y poner en interfaz principal
            service.Commit();
            //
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