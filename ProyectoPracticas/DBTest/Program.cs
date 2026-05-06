using System;
using System.Data.Entity.Validation;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GestAca.Entities;
using GestAca.Persistence;
using System.Net;
using System.Reflection.Emit;
using System.Xml.Linq;

namespace DBTest
{
    class Program
    {
        static void Main(string[] args)
        {

            try
            {
                new Program();
            }
            catch (Exception e)
            {
                printError(e);
            }
            Console.WriteLine("\nPulse una tecla para salir");
            Console.ReadLine();
        }

        static void printError(Exception e)
        {
            while (e != null)
            {
                if (e is DbEntityValidationException)
                {
                    DbEntityValidationException dbe = (DbEntityValidationException)e;

                    foreach (var eve in dbe.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Console.WriteLine("- Property: \"{0}\", Value: \"{1}\", Error: \"{2}\"",
                                ve.PropertyName,
                                eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName),
                                ve.ErrorMessage);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: " + e.Message);
                }
                e = e.InnerException;
            }
        }


        Program()
        {
            IDAL dal = new EntityFrameworkDAL(new GestAcaDbContext());

            CreateSampleDB(dal);
            PrintSampleDB(dal);
        }

        private void CreateSampleDB(IDAL dal)
        {
            DateTime maxDate = new DateTime(2012, 7, 25); // 25/07/2012
            DateTime minDate = new DateTime(2010, 5, 9); // 09/05/2010
            DateTime maxDate2 = new DateTime(2015, 11, 30); // 30/11/2015
            DateTime minDate2 = new DateTime(2013, 2, 3); // 03/02/2013
            dal.RemoveAllData();

            Console.WriteLine("CREANDO LOS DATOS Y ALMACENANDOLOS EN LA BD");
            Console.WriteLine("===========================================");

            Console.WriteLine("\n// CREACIÓN DE CURSOS");
            //public Course(string descr, string name) CREAR OBJETOS PERSISTENTES
            Course aCourse1 = new Course("Curso Introductorio Ingenieria Software", "Software Engineering");
            dal.Insert<Course>(aCourse1);
            dal.Commit();
            Course aCourse2 = new Course("Curso Introductorio de Estructuras de datos", "Data Structures");
            dal.Insert<Course>(aCourse2);
            dal.Commit();

            // Populate here the rest of the database
            // Add missing code here
            Console.WriteLine("\n// CREACIÓN DE PROFESORES");


            Teacher teacher1 = new Teacher("ana@example.com", "2347", "Ana", 46, "2348");
            dal.Insert<Teacher>(teacher1);
            dal.Commit();

            Teacher teacher2 = new Teacher("mariapelaez@example.com", "22", "Maria", 3800, "hola");
            dal.Insert<Teacher>(teacher2);
            dal.Commit();
                 
            Console.WriteLine("\n// CREACIÓN DE CURSOS IMPARTIDOS");

            TaughtCourse taughtCourse4 = new TaughtCourse(maxDate, 2, 8, 10, minDate, "fisica", 500, aCourse1);
            dal.Insert<TaughtCourse>(taughtCourse4);
            dal.Commit();

            TaughtCourse taughtCourse5 = new TaughtCourse(maxDate2, 3, 8, 10, minDate2, "fisica", 502, aCourse2);
            dal.Insert<TaughtCourse>(taughtCourse5);
            dal.Commit();

            Console.WriteLine("\n// CREACIÓN DE ESTUDIANTES");

            List<Student> students = new List<Student>();

            //Generar 10 estudiantes en un taughtCourse4

            for (int i = 0; i < 10; i++) {
                //Crear 10 estudiantes para una inscripcion
                Student student = Student.GenerarEstudiantes(i);
                students.Add(student);

                dal.Insert<Student>(student);
                dal.Commit();

                //Crear una inscripcion para cada estudiante
                Enrollment enrollment = new Enrollment(DateTime.Now, true, student, taughtCourse4);
                dal.Insert<Enrollment>(enrollment);
                dal.Commit();

                //Crear ausencias para la inscripción y asociar las ausencias al objeto de inscripción
                Absence absence1 = new Absence(DateTime.Now.AddDays(-1));
                enrollment.Absences.Add(absence1);
                dal.Insert<Absence>(absence1);
                dal.Commit();

                Absence absence2 = new Absence(DateTime.Now.AddDays(-3));
                enrollment.Absences.Add(absence2);
                dal.Insert<Absence>(absence2);
                dal.Commit();
            }



            Console.WriteLine("\n// CREACIÓN DE AULAS");

            Classroom classroom1 = new Classroom(20, "Aula 23");
            classroom1.TaughtCourses.Add(taughtCourse4);
            dal.Insert<Classroom>(classroom1);
            dal.Commit();

            Classroom classroom2 = new Classroom(500, "Aula 22");
            classroom2.TaughtCourses.Add(taughtCourse5);
            dal.Insert<Classroom>(classroom2);
            dal.Commit();


        }


        private void PrintSampleDB(IDAL dal)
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


            }
        }

    }