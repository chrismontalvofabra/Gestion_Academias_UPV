using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    public partial class Teacher
    {
        public Teacher()
        {
            //Colecciones
            this.TaughtCourses = new List<TaughtCourse>();
        }
        public Teacher(string address, string id, string name, 
            int zipCode, string ssn) : base(address, id,  name, zipCode)
        {
            //Atributos
            this.Ssn = ssn;
            //Colecciones
            this.TaughtCourses = new List<TaughtCourse>();
        }

        //Comprueba si el periodo de las clases de un profesor es compatible con taughtCourse
        public bool FitsScheduling(TaughtCourse taughtCourse)
        {
            foreach (TaughtCourse tC in this.TaughtCourses)
            {
                if (!tC.FitsScheduling(taughtCourse))
                    return false;
            }
            return true;
        }

        public override string ToString()
        {
            return this.Name;
        }
    }
}