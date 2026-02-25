
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Drawing;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Assignment_1_OOP
{
           #region Part 02
    
    //// Representing ticket types
    //enum ticketType
    //{
    //    Standard,
    //    VIP,
    //    IMAX
    //}

    //// Representing seat location with structs
    //struct seatLocation
    //{
    //    public char Row;
    //    public int Number;
    //}

    //// Creating Ticket class with its fields and methods
    //class Ticket
    //{
    //    // Fields
    //    public string movieName;
    //    public ticketType type;
    //    public seatLocation seat;
    //    private double price;


    //    // using 2 constructors for intialization and seting default values
    //    public Ticket(string movieName , ticketType type , seatLocation seat , double price)
    //    {
    //        movieName = movieName;
    //        type = type;
    //        seat = seat;
    //        price = price;
    //    }


    //    //how to set default seatLocation Here ???
    //    public Ticket(string movieName) : this(movieName,ticketType.Standard,50.0)
    //    {
    //    }

    //    // Methods
    //    public double CalcTotal(double taxPercent) {
    //        double tax = price * taxPercent / 100;
    //        double totalPrice = price + tax;
    //        return totalPrice;
    //    }

    //    public void ApplyDiscount(double discountAmount)
    //    {
    //        if (discountAmount > 0 && discountAmount <= price)
    //        {
    //            price -= discountAmount;
    //            discountAmount = 0; 
    //        }
    //    }

    //    public void PrintTicket(double total)
    //    {
    //        Console.WriteLine("===== Ticket Info =====");
    //        Console.WriteLine($"Movie : {movieName}");
    //        Console.WriteLine($"Type : {type}");
    //        Console.WriteLine($"Seat : {seat.Row}{seat.Number}");
    //        Console.WriteLine($"Price : {price}");
    //        Console.WriteLine($"Total : {total}");
    //    }
         

    //}
    #endregion

    internal class Program
    {
      
        static void Main(string[] args)
        {
        #region Assignment

        #region Part 01

        #region Q1

        // First of all Struct is a value type and Class is reference type
        // so Struct takes a copy of value
        // while Class take copy of the reference

        // Exampe on Struct:
        // struct Student {
        //  public string name;
        //  public int age ;
        // }

        // Student s01;
        // s01.name = "Sara";  
        // Student s02 = s01; // here s02 will take a copy of s01 ("Sara")
        // s01.name = "Hana"; // any change in s01 will not affect s02
        // so s01 = "Hana" , s02 = "Sara"

        // Example on Class:
        // class Student {
        //    public string name;
        //    public int age ;
        // }

        // Student s01 = new Student();
        // s01.name = "Sara";  
        // Student s02 = s01; // here s02 will take a copy of the reference of s01
        // s01.name = "Hana"; // so any change in s01 will also affect s01
        // so s01 = "Hana" , s02 = "Hana"

        #endregion

        #region Q2

        // Public Access Modifier : It is acessible from anywhere in the application in the same project or different one 
        // Private Access Modifier : It is only acessible within the same class or struct which it is defined in and not acessable outside the class

        // Example 
        // class Student {
        //  public string name;
        //  private string grade;
        // }

        // Student s01 = new Student();
        // s01.name = "Sara"; // because name is public so we can acess it 
        // s01.grade = "A"; // an error will appear here bc grade is private and we can't access it 

        #endregion

        #region Q3

        // To create class library
        // 1. Right click on solution and select Add
        // 2. We will select new project
        // 3. Then select the type of project which is Class Library
        // 4. Then we name it and it is now ready
        //        namespace ClassLibraryTest;
        //{
        //    public class Class1
        //    {
        //        public int Add(int a, int b)
        //        {
        //            return a + b;
        //        }
        //    }
        //}

        // If we want to use a class library 
        // First we call it by "using" keyword
        // then we create we can create an object from it and use its methods 
        // using  ClassLibraryTest;

        // Class1 add = new Class1();
        // Console.WriteLine(add.Add(10, 10));

        #endregion

        #region Q4

        // Class Library is a separate project that have reusable classes but doesn't have Main method

        // Why to use it :
        // 1. Resuability : we can write the code once and use it in any project
        // 2. Organization : we can separate concerns into different projects
        // 3. Maintenance : we can fixing an error once and all projects benefit

        #endregion

        #endregion

        #region Part 02

        //    // the console app
        //    Console.WriteLine("Enter Movie Name: ");
        //    string movieName = Console.ReadLine();

        //    Console.WriteLine("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
        //    int ticketType = int.Parse(Console.ReadLine());

        //    Console.WriteLine("Enter Seat Row (A, B, C ...) ");
        //    char seatRow = char.Parse(Console.ReadLine());

        //    Console.WriteLine("Enter Seat Number: ");
        //    int number = int.Parse(Console.ReadLine());

        //    Console.WriteLine($"Enter Price: ");
        //    double price = double.Parse(Console.ReadLine());

        //    Console.WriteLine($"Enter Discount Amount: ");
        //    double discountAmount = double.Parse(Console.ReadLine());


        //    ticketType type = (ticketType)ticketType;
        //    seatLocation seat = new seatLocation
        //    {
        //        Row = seatRow,
        //        Number = number
        //    };

        //    // Creating an object from type Ticket
        //    Ticket ticket = new Ticket(movieName , type , seat , price );

        //    // calling the method in class Ticket
        //    double total = ticket.CalcTotal(14);
        //    ticket.PrintTicket(total);


        //    Console.WriteLine("===== After Discount =====");
        //    Console.WriteLine($"Discount Before : {discountAmount}");
        //    ticket.ApplyDiscount(discountAmount);
        //    Console.WriteLine($"Discount After : {discountAmount}");
        //    Console.WriteLine($"Movie : {ticket.movieName}");
        //    Console.WriteLine($"Type : {ticket.type}");
        //}


        #endregion

        #endregion


        #region Demo

        #region Pillars of OOP

        //1. Encapsulation : means bundling data and the methods that operate on it inside a single unit (class), and hiding internal details from the outside world.
        //2. Abstraction : means showing only the essential features of an object and hiding the complex implementation details.
        //3. Polymorphism : means "many forms" — the same method name can behave differently depending on the object that calls it
        //4. Inheritance : allows a class to inherit properties and methods from another class, promoting code reuse and establishing a parent-child relationship.

        #endregion

        #region User-Defined Data Types
        #region Intro
        // if we want to describe a Student
        // these variables are for every one 
        //    string studentName;
        //    int studentAge;
        //    double studentGPA;

        //    // if i want to make these variab;es to represent specific thing
        //    // we will use Class :

        //    class Student
        //{
        //    string Name;
        //    int Age;
        //    double GPA;
        //} // these data are related to Student now
        #endregion

        #region Types

        // 1- Namespace
        // 2- Class 
        // 3- Struct
        // 4- Enum
        // 5. Interface
        // 6. Record

        #endregion

        #endregion

        #region Class in C#

        // A class is a reference type that serves as a blueprint for creating objects. It defines what data an object holds and what it can do.

        // Example :
        //    class Student
        //{
        //    public string Name;
        //    public int Age;

        //    public void Introduce()
        //    {
        //        Console.WriteLine($"Hi, I'm {Name}, age {Age}");
        //    }
        //}

        // To create object :
        //Student std01 = new Student();
        //std01.Name = "Sara";
        //std01.Age = 20;

        #region Constructors 
        //A constructor is a special method that runs automatically when you create a new object. It initializes the object's data.
        // Constructor 
        //        Student(string name, int age) // has the same name as the Class
        //{
        //            Name = name;
        //            Age = age;
        //        }

        // usage : 
        // Student s = new Student("Sara", 20);


        // we can overload the constructor : 

        //        public Employee()
        //{
        //    Name = "Unknown";
        //    Salary = 0;
        //}

        //public Employee(string name) // can take 1 parameter
        //{
        //    Name = name;
        //    Salary = 3000;
        //}
        //public Employee(string name, double salary) // can take 2 parameters
        //{
        //    Name = name;
        //    Salary = salary;
        //}
        #endregion

        #endregion

        #region Struct in C#
        // A struct is a value type used to represent small, lightweight data. It groups related fields together.

        // Example 
        //struct Point
        //{
        //     public int X;
        //     public int Y;
        //}

        // usage : 

        //Point p1;
        //p1.X = 10;
        //p1.Y = 20;

        //Point p2 = p1;   
        //p2.X = 99; // here it only takes copy


        #endregion

        #region Class vs Struct
        // we will take example to know the dfifernece between them

        // Exampe on Struct:
        // struct Student {
        //  public string name;
        //  public int age ;
        // }

        // Student s01;
        // s01.name = "Sara";  
        // Student s02 = s01; // here s02 will take a copy of s01 ("Sara")
        // s01.name = "Hana"; // any change in s01 will not affect s02
        // so s01 = "Hana" , s02 = "Sara"

        // Example on Class:
        // class Student {
        //    public string name;
        //    public int age ;
        // }

        // Student s01 = new Student();
        // s01.name = "Sara";  
        // Student s02 = s01; // here s02 will take a copy of the reference of s01
        // s01.name = "Hana"; // so any change in s01 will also affect s01
        // so s01 = "Hana" , s02 = "Hana"

        #endregion

        #region Class Library
        // A Class Library is a separate project that contains reusable classes, but has no Main method and cannot run on its own. It compiles into a .dll file (Dynamic Link Library).

        // Why to use it :
        // 1. Resuability : we can write the code once and use it in any project
        // 2. Organization : we can separate concerns into different projects
        // 3. Maintenance : we can fixing an error once and all projects benefit

        // usage 
        // namespace MathLib
        //        {
        //public class Calculator
        //    {
        //        public int Add(int a, int b)
        //        {
        //            return a + b;
        //        }
        //    }
        //}

        // using it in my project :
        //using MathLib;

        //Calculator calc = new Calculator(); // creating object
        //Console.WriteLine(calc.Add(3, 5));

        #endregion

        #region Access Modifiers
        // Access modifiers are keywords that control who can access your types (classes, structs) and their members (fields, methods, properties). They are the foundation of encapsulation in OOP.
        // Access Modifiers : //private
        //private protected
        //protected
        //internal
        //protected internal
        //public

// private:
//Accessibility: The member is only accessible within the class or struct it is defined in
//Usage: Use for members that should only be accessible within the class

// internal:
//Accessibility: The member is accessible only within the same assembly
//Usage: Use when you want the member to be accessible only within the same project/assembly

//public:
//Accessibility: The member is accessible from anywhere in the application
//Usage: Use when you want to expose a class or method to other code

        #endregion



        #endregion
    }
    }
}
