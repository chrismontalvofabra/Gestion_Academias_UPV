using GestAca.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    public partial class TaughtCourse
    {
        public TaughtCourse() { 
            //Colecciones
            this.Teachers = new List<Teacher>();
            this.Enrollments = new List<Enrollment>();
        }
        public TaughtCourse(DateTime endDate, int id, 
            int quotas, 
            int sessionDuration, DateTime startDateTime, 
            string teachingDay, int totalPrice, Course course) :this()
        {
            //Atributos
            this.EndDate = endDate;
            this.Id = id;
            this.Quotas = quotas;
            this.SessionDuration = sessionDuration;
            this.StartDateTime = startDateTime;
            this.TeachingDay = teachingDay;
            this.TotalPrice = totalPrice;
            //Relaciones a 1
            this.Course = course;
        }

        public void AssignClassroom(Classroom classroom)
        {
            if (this.Enrollments.Count > classroom.MaxCapacity)
                throw new ServiceException("No hay suficiente capacidad en Classroom para dar clase a todos los Enrollments");

            if (!classroom.FitsScheduling(this))
                throw new ServiceException("No pueden haber dos cursos simultaneamente en un Classroom");
            
            this.Classroom = classroom;
        }

        public void AssignTeacher(Teacher teacher)
        {
            if(!teacher.FitsScheduling(this))
                throw new ServiceException("El horario del Profesor no es compatible con el curso");

            Teachers.Add(teacher);
        }

        public bool FitsScheduling(TaughtCourse taughtCourse)
        {
            if (taughtCourse.StartDateTime < this.EndDate && taughtCourse.EndDate > this.StartDateTime)
                return false;
            return true;
        }

        public bool IsUpcoming()
        {
            return this.StartDateTime > DateTime.Now;
        }

        public bool IsEnrolled(Student student)
        {
            foreach (Enrollment enrollment in this.Enrollments)
            {
                if (enrollment.Student.Id == student.Id)
                {
                    return true;
                }
            }
            return false;
        }

        public override string ToString()
        {
            return this.Course.Name;
        }
    }
}