/**
Create a new class ParameterDemo.
In this class, create a method Increase(ref int number) that increases the number by 10.
Create a method name GetFullName(out string fullname) which will assign your full name into the out parameter.
Create a method SumAll(params int[] numbers) which will return the sum of all numbers passed into the method.
Now in Program.cs:
Create an object of the ParameterDemo class and call all three methods following their respective procedures.

 **/using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week4Workshop
{
    internal class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number += 10;
        }
        public void GetFullName(out string fullname)
        {
            fullname = "Prerna Rai";
        }
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
