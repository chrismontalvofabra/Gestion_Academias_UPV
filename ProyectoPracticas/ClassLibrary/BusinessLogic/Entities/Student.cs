using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestAca.Entities
{
    public partial class Student
    {
        public Student() {
            //Colecciones
            this.Enrollments = new List<Enrollment>();
        }

        public Student(string address, string id, string name, 
            int zipCode, string iban) : base(address, id, name, zipCode)
        {
            //Atributos
            this.IBAN = iban;
            //Colecciones
            this.Enrollments = new List<Enrollment>();
        }

        public static Student GenerarEstudiantes(int index) {
            Random random = new Random();

            // Listas predefinidas de nombres y apellidos
            string[] firstNames = { "Juan", "María", "Carlos", "Ana", "Luis", "Carmen" };
            string[] lastNames = { "García", "Pérez", "López", "Martínez", "Hernández", "González" };

            // Datos aleatorios
            string firstName = firstNames[random.Next(firstNames.Length)];
            string lastName = lastNames[random.Next(lastNames.Length)];
            string fullName = $"{firstName} {lastName}";

            string address = $"{fullName.ToLower().Replace(" ", ".")}@example.com"; // Email
            string id = $"STU-{1000 + index}"; // ID único basado en el índice
            int zipCode = 1000 + index; // Incremental
            string iban = $"IBAN-{random.Next(100000000, 999999999)}"; // Longitud fija de 9 dígitos

            // Crear y devolver la instancia
            return new Student(address, id, fullName, zipCode, iban);
        }

        public override string ToString() {
            return "Nombre: "+this.Name+", DNI: " + this.Id+", Dirección: " +this.Address+
                ", Código Postal: "+this.ZipCode+", IBAN: "+this.IBAN;
        }
    }
}