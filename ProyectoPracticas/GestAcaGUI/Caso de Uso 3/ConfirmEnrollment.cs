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
    public partial class ConfirmEnrollment : ShowStudent
    {
        private TaughtCourse selectedTaughtCourse;
        private Student selectedStudent;
        private SelectTC3 selectedTC3;
        private FindStudent findStudent;

        public ConfirmEnrollment() : base()
        {
            InitializeComponent();
        }

        public ConfirmEnrollment(TaughtCourse taughtCourse, Student student, IGestAcaService service, 
            FindStudent f, SelectTC3 s) : base(service) 
        {
            InitializeComponent();
            this.selectedStudent = student;
            this.selectedTaughtCourse = taughtCourse;
            this.findStudent = f;
            this.selectedTC3 = s;
        }

        private void ConfirmEnrollment_Load(object sender, EventArgs e)
        {
            label5.Text = selectedStudent.Name;
            label6.Text = selectedStudent.Address;
            label7.Text = selectedStudent.ZipCode.ToString();
            label8.Text = selectedStudent.IBAN;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            Classroom classroom = selectedTaughtCourse?.Classroom;
            if (classroom!=null && selectedTaughtCourse.Enrollments.Count < classroom.MaxCapacity)
            {
                service.AddEnrollment(new Enrollment(DateTime.Now, true, selectedStudent, selectedTaughtCourse));
                DialogResult answer = MessageBox.Show(this,
                        "El estudiante con DNI: " + this.selectedStudent.Id + ", se ha inscrito correctamente en " +
                        "el curso de " + selectedTaughtCourse.Course.Name + " [" + selectedTaughtCourse.Id + "]",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                DialogResult answer = MessageBox.Show(this, 
                    "No quedan plazas para este curso. ¿Desea volver a escoger curso?",
                    "Error",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);
                if (answer == DialogResult.Yes)
                {
                    this.Close();
                    this.selectedTC3.Close();
                    this.findStudent.Close();
                    var selectTC3_2 = new SelectTC3(service, this.selectedStudent.Id);
                    selectTC3_2.ShowDialog();
                }
                if (answer == DialogResult.No)
                {
                    this.Close();
                    this.findStudent.Close();
                    this.selectedTC3.Close();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
