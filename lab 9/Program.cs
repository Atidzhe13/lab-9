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
            Console.WriteLine("Data circle");
            Console.WriteLine("----------------------");
            Console.WriteLine("First circle");
            Circle circle1 = new Circle(); //konstruktor bez parametri
            circle1.Input();
            circle1.Output();
            Console.WriteLine();
            Console.WriteLine("Second circle with fixed radius 4");
            Circle circle2 = new Circle(4); //konstruktor s parameti
            circle2.Output();
            Console.WriteLine();

            Console.WriteLine("||||||||||||||||||||||||||||||||||||||||||||||||||||||||");

            Console.WriteLine("Data cone");
            Console.WriteLine("----------------------");
            Console.WriteLine("First cone with radius from the first circle");
            Cone cone1 = new Cone(); //konstruktor bez parametri
            cone1.Radius = circle1.Radius;
            cone1.Input();
            cone1.Output();
            Console.WriteLine();
            Console.WriteLine("Second cone with fixed values for height: 10 and for radius: 4");
            Cone cone2 = new Cone(10, 4); //konstruktor s parametri
            cone2.Output();
            Console.WriteLine();

            Console.WriteLine("||||||||||||||||||||||||||||||||||||||||||||||||||||||||");

            Console.WriteLine("Data cylinder");
            Console.WriteLine("----------------------");
            Console.WriteLine("First cylinder with radius from the first circle");
            Cylinder cylinder1 = new Cylinder(); //konstruktor bez parametri
            cylinder1.Radius = circle1.Radius;
            cylinder1.Height = cone1.Height;
            cylinder1.Output();
            Console.WriteLine();
            Console.WriteLine("Second cylinder with fixed values for height: 10 and for radius: 4");
            Cylinder cylinder2 = new Cylinder(10, 4); //konstruktor s parametri
            cylinder2.Output();
        }
        class Circle
        {
            protected double radius;

            public Circle() //konstructor bez parametri
            {
                radius = 0;
            }

            public Circle(double r)
            {
                radius = r;
            }

            public double Radius
            {
                get { return radius; }
                set { radius = value; }
            }

            public double Area()
            {
                return Math.PI * radius * radius;
            }

            public virtual void Input()
            {
                Console.Write("Enter a value for radius: ");
                radius = double.Parse(Console.ReadLine());
            }

            public virtual void Output()
            {
                Console.WriteLine($"Area of circle is {Area():f2}");
            }
        }

        class Cone: Circle
        {
            protected double height;
            

            public Cone():base() //konstruktor bez parametri
            {
                height = 0;
            }

            public Cone(double h, double r): base(r) //konstruktor s parametri
            {
                height = h;
            }

            public double Height
            {
                get { return height; }
                set { height = value; }
            }


            public override void Input()
            {
                Console.Write("Enter value for height: ");
                height = double.Parse(Console.ReadLine());
            }

            public override void Output()
            {
                Console.WriteLine($"Volume of cone is {Volume():f2}");
            }

            public double Volume()
            {
                return (1.0 / 3.0) * height * Math.PI * radius * radius;
            }
        }

        class Cylinder: Circle
        {
            private double height;


            public Cylinder() : base() //konstruktor bez parametri
            {
                height = 0;
            }

            public double Height
            {
                get { return height; }
                set { height = value; }
            }

            public Cylinder(double h, double r) : base(r) //konstruktor s parametri
            {
                height = h;
            }

            public override void Output()
            {
                Console.WriteLine($"Volume of cylinder is {Volume():f2}");
            }

            public double Volume()
            {
                return height * Math.PI * radius * radius;
            }
        }
    }
}

