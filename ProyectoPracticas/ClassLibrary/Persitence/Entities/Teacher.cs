using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    
    public partial class Teacher:Person
    {
        //Atributos
        public string Ssn { get; set; }
        //Relación a Muchos
        public virtual ICollection<TaughtCourse> TaughtCourses { get; set; }
    }
}