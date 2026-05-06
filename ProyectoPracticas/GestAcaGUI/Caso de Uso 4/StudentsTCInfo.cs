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
    public partial class StudentsTCInfo : BaseForm
    {
        private ICollection<Enrollment> enrollments;
        public StudentsTCInfo() : base()
        {
            InitializeComponent();
        }

        public StudentsTCInfo(ICollection<Enrollment> enrollments, IGestAcaService service) : base(service)
        {
            InitializeComponent();
            this.enrollments = enrollments;
            this.Shown += ShowStudentsTCInfo_Shown;
        }

        //Cada vez que se cierra y se vuelva a mostrar el formulario refresca la Información con LoadData()
        private void ShowStudentsTCInfo_Shown(object sender, EventArgs e)
        {
            LoadData();
        }

        public void LoadData() 
        {
            //Muestra los datos de las inscripciones de un curso
            BindingList<object> bindinglist = new BindingList<object>();
            string payment;
            foreach (Enrollment enrollment in this.enrollments)
            {
                payment = (enrollment.UniquePayment) ? "Único" : "Mensual";
                bindinglist.Add(new
                {
                    ds_Name = enrollment.Student.Name,
                    ds_Payment = payment,
                });
            }
            enrollmentsBindingSource.DataSource = bindinglist;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
