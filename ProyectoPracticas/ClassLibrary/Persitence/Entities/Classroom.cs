using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    public partial class Classroom
    {
        //Atributos
        public int MaxCapacity { get; set; }

        [Key]
        public string Name { get; set; }
        //Relaciones
        public virtual ICollection<TaughtCourse> TaughtCourses { get; set; }

       
    }
}
