using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestAca.Entities;




namespace GestAca.Services
{
    public interface IGestAcaService
    {
        void RemoveAllData();
        void Commit();

        // Necesario para la inicialización de la BD
        void DBInitialization();
        void AddTeacher(Teacher teacher);
		void AddClassroom(Classroom classroom);
        void AddCourse(Course course);
        void AddTaughtCourse(TaughtCourse tcourse);


        //
        // A partir de aquí los necesarios para los CU solicitados
        //
        
        IList<Teacher> FindAllTeachers();
        IList<Teacher> FindCompatibleTeachers(TaughtCourse tc);
        IList<Course> FindAllCourses();
        IList<TaughtCourse> FindAllTaughtCourses();
        IList<TaughtCourse> FindUpcomingTaughtCourses();
        IList<Classroom> FindAllClassrooms();
        IList<TaughtCourse> FindTaughtCoursesByName(string name);
        Student FindStudentByDNI(string id);
        TaughtCourse FindTaughtCourseById(int id);
        void AddStudent(Student student);
        void AddEnrollment(Enrollment enrollment);
        
        //Testing
        void PrintSampleDB();
    }
}
