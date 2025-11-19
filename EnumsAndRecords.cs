/**Create and enum named DayType with values Weekday and Weekend.
In Program.cs, ask the user to input the day (Example: "Sunday").
If the day entered is either Friday or Saturday, print "It is: Weekend" otherwise print "It is: Weekday".
Create a record Book(string title, string author, double price).
In Program.cs:
Create an object for book and assign the values.
Now create another object and by using with expression, change the title and price.
Print the value of first object.
Deconstruct the second object into three variables and print them.**/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week4Workshop
{
    public enum DayType
    {
        Weekday,
        Weekend
    }

    public record Book(string title, string author, double price);
}
