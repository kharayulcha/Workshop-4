/**
Inside a new class named Student, perform following tasks:
Create 3 instance fields for storing any of the student details.
Create 1 static field 
In Program.cs class, create two objects of Student.
Assign different values for instance fields for both object.
Display the field values of both objects and print the static field.
**/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week4Workshop
{
    internal class Student
    {
        public string name;
        public int age;
        public string course;

        public static string schoolName ="Itahari Internaltional College";

    }
}
