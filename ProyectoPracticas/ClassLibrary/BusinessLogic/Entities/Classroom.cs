using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    public partial class Classroom
    {
        public Classroom(int maxCapacity, string name):this()
        {
            MaxCapacity = maxCapacity;
            Name = name;
        }
        public Classroom()
        {
            this.TaughtCourses = new List<TaughtCourse>();
        }

        public bool FitsScheduling(TaughtCourse taughtCourse)
        {
            foreach (TaughtCourse tC in this.TaughtCourses) {
                if (!tC.FitsScheduling(taughtCourse))
                    return false;
            }
            return true;
        }

        public override string ToString() {
            return this.Name;
        }
    }
}
      