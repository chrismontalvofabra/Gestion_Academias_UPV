using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    public partial class Absence
    {
        //Atributos
        public DateTime Date { get; set; }
        [Key()]
        public int Id { get; set; }

        public virtual Enrollment Enrollment { get; set; }
    }
}