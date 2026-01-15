using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
namespace lab_9
{
    class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();

            Console.WriteLine("Enter data for student");
            student.Input();
            Console.WriteLine("----------------------------------");
            Console.WriteLine("\nStudents data");
            student.Output();

        }

        class Person
        {
            protected string name = "";
            protected string citizenshipNumber = "";
            protected string personalID = "";

            public virtual void Input()
            {
                Console.Write("Enter name: ");
                name = Console.ReadLine();
                Console.Write("Enter citizenship number: ");
                citizenshipNumber = Console.ReadLine();
                Console.Write("Enter personal ID: ");
                personalID = Console.ReadLine();
            }

            public virtual void Output()
            {
                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"Citizenship Number: {citizenshipNumber}");
                Console.WriteLine($"Personal ID: {personalID}");
            }

        }

        class Student:Person
        {
            protected string specialty ="";
            protected string group ="";
            protected string facultyNumber ="";
            
            public override void Input()
            {
                base.Input();
                Console.Write("Enter spacialty: ");
                specialty = Console.ReadLine();
                Console.Write("Enter group: ");
                group = Console.ReadLine();
                Console.Write("Enter faculty number: ");
                facultyNumber = Console.ReadLine();

            }

            public override void Output()
            {
                base.Output();
                Console.WriteLine($"Specialty: {specialty}");
                Console.WriteLine($"Group: {group}");
                Console.WriteLine($"Faculty number: {facultyNumber}");
            }
        }
    }
}
