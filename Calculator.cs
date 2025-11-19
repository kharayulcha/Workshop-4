/**
Create a new class Calculator and perform following tasks:
Create a void method named PrintWelcome() that prints "Welcome to the Calculator".
Create a method named Add(int num1, int num2) with suitable return type and return the addition.
Create another method named Multiply(int num1, int num2) make num2 an optional parameter and keep its default value as 1 and return the multiplication of two numbers.   
In Program.cs, call the methods by creating an object and then print the values.
 **/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week4Workshop
{
    internal class Calculator
    {
        public Calculator() { }
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");

        }
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }

    }

}
