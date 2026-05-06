using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    public partial class Enrollment
    {
        public Enrollment(DateTime enrollmentDate, 
            bool uniquePayment, Student student, TaughtCourse taughtCourse) :this() 
        {
            //Atributos
            this.EnrollmentDate = enrollmentDate;
            this.UniquePayment = uniquePayment;
            this.CancellationDate = null;
            //Relaciones
            this.Student = student;
            this.TaughtCourse = taughtCourse;
        }
        public Enrollment()
        { 
            this.Absences = new List<Absence>();
        }   
    }
}
