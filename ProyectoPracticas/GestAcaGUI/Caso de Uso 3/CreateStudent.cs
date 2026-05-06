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

namespace GestAcaGUI
{
    public partial class CreateStudent : ShowStudent
    {
        private string dni;

        public CreateStudent() : base()
        {
            InitializeComponent();
        }

        public CreateStudent(IGestAcaService service, string dni) : base(service)
        {
            InitializeComponent();
            this.dni = dni;
        }
        private void CreateStudent_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public void LoadData() 
        {
            btnCreate.Enabled = false;
            textBox5.Text = dni;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (FieldsOK())
            {
                string name = (string)textBox1.Text;
                string address = (string)textBox2.Text;
                int zipCode = int.Parse(((string)textBox3.Text));
                string IBAN = (string)textBox4.Text;
                service.AddStudent(new Student(address, dni,name, zipCode, IBAN));
                DialogResult answer = MessageBox.Show(this,
                    "El estudiante con DNI: " + this.dni + ", se ha registrado correctamente",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.Close();
            }
            /*
            Student student = new Student();
            service.AddStudent(student);
            */
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CheckEmptyness();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            CheckEmptyness();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            CheckEmptyness();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            CheckEmptyness();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            CheckEmptyness();
        }

        private void CheckEmptyness()
        {
                btnCreate.Enabled = !(string.IsNullOrEmpty(textBox1.Text) || 
                string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) || string.IsNullOrWhiteSpace(textBox5.Text));
        }

        private bool FieldsOK()
        {
            
            string zipCodePattern = @"^\d{5}$";
            string namePattern = @"^[^\d]*$";

            string dniPattern = @"^\d{8}[A-Z]$";
            if (!Regex.IsMatch((string)textBox1.Text, namePattern))
            {
                DialogResult answer = MessageBox.Show(this,
                    "Un nombre no puede contener números",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            if (!Regex.IsMatch((string)textBox5.Text, dniPattern))
            {
                DialogResult answer = MessageBox.Show(this,
                    "El formato DNI no es correcto \n(DNI -> 8 números y 1 letra mayúscula)",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            
            if (!Regex.IsMatch((string)textBox3.Text, zipCodePattern))
            {
                DialogResult answer = MessageBox.Show(this,
                    "El formato del Código Postal no es correcto \n(CP -> 5 números)",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            
            return true;
        }
    }
}
