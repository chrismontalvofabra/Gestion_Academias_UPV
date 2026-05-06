using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using GestAca.Entities;
using GestAca.Persistence;


namespace GestAca.Services
{
    public class GestAcaService : IGestAcaService
    {
        private readonly IDAL dal;

        public GestAcaService(IDAL dal)
        {
            this.dal = dal;
        }

        /// <summary>
        /// Borra todos los datos de la BD
        /// </summary>
        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        /// <summary>
        /// Salva todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        /// </summary>
        public void Commit()
        {
            dal.Commit();
        }

        public void DBInitialization()
        {
            RemoveAllData();

            // Dar de alta unos profesores para poder usarlos luego
            AddTeacher(new Teacher("C/San Cristobal 10", "11111111A", "Prof1", 46022, "SSN11111111A"));
            AddTeacher(new Teacher("Av. La Informatica 20", "22222222B", "Prof2", 46022, "SSN22222222B"));
            AddTeacher(new Teacher("C/Sulfurosa 30", "33333333C", "Prof3", 46022, "SSN33333333B"));

            // Dar de alta unas aulas para poder usarlas luego
            AddClassroom(new Classroom(20, "1A"));
            AddClassroom(new Classroom(5, "1G"));
            AddClassroom(new Classroom(1, "1Z"));

            // Dar de alta unos cursos para poder usarlos luego
            Course aCourse1 = new Course("Curso Introductorio Ingenieria Software", "Software Engineering");
            AddCourse(aCourse1);
            Course aCourse2 = new Course("Curso Introductorio de Estructuras de datos", "Data Structures");
            AddCourse(aCourse2);
            AddCourse(new Course("Curso avanzado de Aerodinámica", "Advance aerodynamics"));

            //Curso empezado en 03/25 Válido para prácticas y recuperación. Se podrán apuntar nuevos estudiantes
            DateTime startDateTime = new DateTime(2025, 3, 24, 9, 30, 0);
            DateTime endDate = new DateTime(2025, 5, 19);
            TaughtCourse aTaughtCourse1 = new TaughtCourse(endDate, 1, 3, 120, startDateTime, "Monday", 1500, aCourse1);
            AddTaughtCourse(aTaughtCourse1);

            // Curso empezado en 04/24
            startDateTime = new DateTime(2024, 4, 15, 12, 0, 0);
            endDate = new DateTime(2024, 11, 30);
            TaughtCourse aTaughtCourse2 = new TaughtCourse(endDate, 2, 2, 120, startDateTime, "Wednesday", 1000, aCourse2);
            AddTaughtCourse(aTaughtCourse2);

            // Curso empezado en 04/26
            startDateTime = new DateTime(2026, 4, 15, 12, 0, 0);
            endDate = new DateTime(2027, 11, 30);
            TaughtCourse aTaughtCourse3 = new TaughtCourse(endDate, 3, 2, 120, startDateTime, "Tuesday", 1700, aCourse1);
            AddTaughtCourse(aTaughtCourse3);

            //Estudiantes
            Student student1 = new Student("C/Example 1", "12345678A", "John Doe", 46001, "IBAN123");
            Student student2 = new Student("C/Example 2", "87654321B", "Jane Smith", 46002, "IBAN456");
            Student student3 = new Student("C/Example 3", "11223344C", "Alice Johnson", 46003, "IBAN789");
            AddStudent(student1);
            AddStudent(student2);
            AddStudent(student3);

            //Enrollments
            
            AddEnrollment(new Enrollment(DateTime.Now, true, student1, aTaughtCourse1));
            AddEnrollment(new Enrollment(DateTime.Now, true, student2, aTaughtCourse1));
            AddEnrollment(new Enrollment(DateTime.Now, true, student3, aTaughtCourse2));
            AddEnrollment(new Enrollment(DateTime.Now, true, student1, aTaughtCourse2));
        }

        #region Teacher
        /// <summary>
        /// Persiste un profesor
        /// </summary>
        /// <param name="teacher"></param>
        /// <exception cref="ServiceException"></exception>
        public void AddTeacher(Teacher teacher)
        {
            // Restricción: No puede haber dos personas con el mismo Id (dni)
            if (dal.GetById<Teacher>(teacher.Id) == null)
            {
                dal.Insert<Teacher>(teacher);
                dal.Commit();
            }
            else
                throw new ServiceException("There is another person with Id " + teacher.Id);
        }
        #endregion

        #region Classroom
        /// <summary>
        /// Persiste un aula
        /// </summary>
        /// <param name="Classroom"></param>
        /// <exception cref="ServiceException"></exception>
        public void AddClassroom(Classroom classroom)
        {
            // Restricción: No puede haber dos aulas con el mismo nombre
            if (!dal.GetWhere<Classroom>(x => x.Name == classroom.Name).Any())
            {
                dal.Insert<Classroom>(classroom);
                dal.Commit();
            }
            else
                throw new ServiceException("There is another classroom with Name " + classroom.Name);
        }
        #endregion

        #region Course
        /// <summary>
        /// Salva en la BD un curso
        /// </summary>
        /// <param name="course"></param>
        /// <exception cref="ServiceException"></exception>
        public void AddCourse(Course course)
        {
            // Restricción: No puede haber dos cursos con el mismo Name
            if (!dal.GetWhere<Course>(x => x.Name == course.Name).Any())
            {
                // Sólo se salva si no hay Name
                dal.Insert<Course>(course);
                dal.Commit();
            }
            else
                throw new ServiceException("Course with name " + course.Name + " already exists.");
        }
        #endregion

        #region TaughtCourse
        /// <summary>
        /// Persiste el curso a impartir
        /// </summary>
        /// <param name="tcourse"></param>
        /// <exception cref="ServiceException"></exception>
        public void AddTaughtCourse(TaughtCourse tcourse)
        {
            // Restricción: No puede haber dos TaughtCourses con el mismo Id
            if (dal.GetById<TaughtCourse>(tcourse.Id) == null)
            {
                dal.Insert<TaughtCourse>(tcourse);
                dal.Commit();
            }
            else
                throw new ServiceException("Taught Course with Id " + tcourse.Id + " already exists.");
        }
        #endregion

        //
        // A partir de aquí vuestros métodos
        //

        #region Teacher  [More Methods]
        public IList<Teacher> FindAllTeachers()
        {
            return new List<Teacher>(dal.GetAll<Teacher>());
        }

        public IList<Teacher> FindCompatibleTeachers(TaughtCourse tc)
        {
            IList<Teacher> compTeach = new List<Teacher>();
            foreach (Teacher teacher in FindAllTeachers())
            {
                if (teacher.FitsScheduling(tc)) 
                    compTeach.Add(teacher);
            }
            return compTeach;
        }
        #endregion

        #region Classroom [More Methods]
        public IList<Classroom> FindAllClassrooms()
        {
            return new List<Classroom>(dal.GetAll<Classroom>());
        }
        #endregion

        #region Course  [More Methods] 
        public IList<Course> FindAllCourses()
        {
            return new List<Course>(dal.GetAll<Course>());
        }
        #endregion

        #region TaughtCourse
        public IList<TaughtCourse> FindAllTaughtCourses()
        {
            return new List<TaughtCourse>(dal.GetAll<TaughtCourse>());
        }

        public TaughtCourse FindTaughtCourseById(int id)
        {
            return dal.GetById<TaughtCourse>(id);
        }

        //Devuelva la lista con los taughtcourses que se iniciaron posterior a la fecha actual
        public IList<TaughtCourse> FindUpcomingTaughtCourses()
        {
            IList<TaughtCourse> taughtCourses = FindAllTaughtCourses();
            List<TaughtCourse> toRemove = new List<TaughtCourse>();

            foreach (TaughtCourse taughtCourse in taughtCourses)
            {
                if (!taughtCourse.IsUpcoming())
                    toRemove.Add(taughtCourse);
            }

            foreach (TaughtCourse taughtCourse in toRemove)
            {
                taughtCourses.Remove(taughtCourse);
            }

            return taughtCourses;
        }

        public IList<TaughtCourse> FindTaughtCoursesByName(string name)
        {
            IList<TaughtCourse> taughtCourses = new List<TaughtCourse>();
            foreach (TaughtCourse tC in FindAllTaughtCourses())
            {
                if (tC.Course.Name == name)
                    taughtCourses.Add(tC);
            }
            return taughtCourses;
        }
        #endregion

        #region Student
        /// <summary>
        /// Persiste un estudiante
        /// </summary>
        /// <param name="student"></param>
        /// <exception cref="ServiceException"></exception>
        public void AddStudent(Student student)
        {
            // Restricción: No puede haber dos personas con el mismo Id (dni)
            if (dal.GetById<Student>(student.Id) == null)
            {
                dal.Insert<Student>(student);
                dal.Commit();
            }
            else
                throw new ServiceException("There is another person with Id " + student.Id);
        }
        public Student FindStudentByDNI(string id)
        {
            return dal.GetById<Student>(id);
        }
        #endregion

        #region Enrollment
        /// <summary>
        /// Persiste una inscripción
        /// </summary>
        /// <param name="enrollment"></param>
        /// <exception cref="ServiceException"></exception>
        public void AddEnrollment(Enrollment enrollment)
        {
            // Restricción: No puede haber dos inscripciones con el mismo Id (dni)
            if (dal.GetById<Enrollment>(enrollment.Id) == null)
            {
                dal.Insert<Enrollment>(enrollment);
                dal.Commit();
            }
            else
                throw new ServiceException("There is another enrollment with Id " + enrollment.Id);
        }
        #endregion

        #region Testing Method
        public void PrintSampleDB()
        {
            Console.WriteLine("\n\nMOSTRANDO LOS DATOS DE LA BD");
            Console.WriteLine("============================\n");

            Console.WriteLine("\nCursos creados:");
            foreach (Course c in dal.GetAll<Course>())
                Console.WriteLine("   Name: " + c.Name + " Description: " + c.Description);

            // Show the rest of the database
            Console.WriteLine("\nProfesores creados:");
            foreach (Teacher t in dal.GetAll<Teacher>())
                Console.WriteLine("   ID: " + t.Id + " Name: " + t.Name);

            Console.WriteLine("\nImparticiones de cursos creados:");
            foreach (Course c in dal.GetAll<Course>())
            {
                Console.WriteLine("   Name: " + c.Name + " Description: " + c.Description);
                foreach (TaughtCourse tc in c.TaughtCourses)
                    Console.WriteLine("      ID: " + tc.Id + " START: " + tc.StartDateTime + " END: " + tc.EndDate);
            }

            Console.WriteLine("\nInscripciones por curso a impartir:");
            foreach (Course c in dal.GetAll<Course>())
            {
                Console.WriteLine("   Name: " + c.Name + " Description: " + c.Description);
                foreach (TaughtCourse tc in c.TaughtCourses)
                {
                    Console.WriteLine("      ID: " + tc.Id + " START: " + tc.StartDateTime + " END: " + tc.EndDate);
                    foreach (Enrollment en in tc.Enrollments)
                        Console.WriteLine("      ---> Student: " + en.Student.Name + " Enrollment Date: " + en.EnrollmentDate);
                }

            }

            Console.WriteLine("\nAulas creadas y sus asignaciones");
            foreach (Classroom o in dal.GetAll<Classroom>())
            {
                Console.WriteLine("   Name: " + o.Name + " Capacity: " + o.MaxCapacity);
                foreach (TaughtCourse tc in o.TaughtCourses)
                    Console.WriteLine("      CourseID: " + tc.Id + " START: " + tc.StartDateTime + " END: " + tc.EndDate + " People: " + tc.Enrollments.Count);
            }

            Console.WriteLine("\nInscripciones de John Doe: 12345678A");
            Student student = dal.GetById<Student>("12345678A");
            if (student != null)
            {
                foreach (Enrollment enrollment in student?.Enrollments)
                {
                    Console.WriteLine("      EnrollmentID: " + enrollment.Id);
                }
            }
        }
        #endregion
    }
}
 