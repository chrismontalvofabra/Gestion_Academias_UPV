using GestAca.Entities;
using GestAca.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestAcaGUI
{
    public partial class FindStudent : BaseForm
    {
        private TaughtCourse selectedTaughtCourse;
        private ConfirmEnrollment confirmEnrollment;
        private SelectTC3 selectTC3;
        private CreateStudent createStudent;


        public FindStudent() : base()
        {
            InitializeComponent();
        }

        public FindStudent(IGestAcaService service, TaughtCourse taughtCourse, SelectTC3 s) : base(service) 
        {
            InitializeComponent();
            this.selectedTaughtCourse = taughtCourse;
            this.selectTC3 = s;
            LoadData();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (ValidDNI())
            {
                if (service.FindStudentByDNI((string)textBox1.Text) != null)
                {
                    Student student = service.FindStudentByDNI((string)textBox1.Text);
                    if (selectedTaughtCourse.IsEnrolled(student))
                    {
                        DialogResult answer = MessageBox.Show(this,
                        "Ya estás inscrito en este curso",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    }
                    else
                    {
                        this.confirmEnrollment = new ConfirmEnrollment(this.selectedTaughtCourse, student, service, this, this.selectTC3);
                        this.confirmEnrollment.ShowDialog();
                    }

                }
                else
                {
                    DialogResult answer = MessageBox.Show(this,
                        "No hay ningún alumno registrado con ese DNI. ¿Desea darlo de alta?",
                        "DNI no encontrado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Asterisk);
                    if (answer == DialogResult.Yes)
                    {
                        this.createStudent = new CreateStudent(service, (string)textBox1.Text);
                        this.createStudent.ShowDialog();
                    }
                    if (answer == DialogResult.No)
                    {

                    }
                }
            } 
            else
            {
                DialogResult answer = MessageBox.Show(this,
                "El formato DNI no es correcto \n(DNI -> 8 números y 1 letra mayúscula)",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void LoadData() 
        {
            btnAccept.Enabled = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
                btnAccept.Enabled = textBox1.Text.Length > 0;
        }

        private bool ValidDNI()
        {
            string dniPattern = @"^\d{8}[A-Z]$";
            if (!Regex.IsMatch((string)textBox1.Text, dniPattern))
                return false;
            return true;
        }
    }
}
