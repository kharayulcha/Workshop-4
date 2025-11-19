namespace week4Workshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Setting students informations 
            Student student1 = new Student();
            student1.name = "Prerna Rai";
            student1.age = 21;
            student1.course = "Computer Science";
            
            Console.WriteLine("Student Name: " + student1.name);
            Console.WriteLine("Student Age: " + student1.age);
            Console.WriteLine("Student Course: " + student1.course);
            Console.WriteLine("School Name: " + Student.schoolName);

            Student student2 = new Student();
            student2.name = "Amit Tamang";
            student2.age = 20;
            student2.course = "Bachlor in business studies";

            Console.WriteLine("Student Name: " + student2.name);
            Console.WriteLine("Student Age: " + student2.age);
            Console.WriteLine("Student Course: " + student2.course);
            Console.WriteLine("School Name: " + Student.schoolName);

            // task 2 calculator 
            Calculator calc = new Calculator();
            calc.PrintWelcome();

            int addResult = calc.Add(10, 5);
            int multiplyResult1 = calc.Multiply(6, 4);
            int multiplyResult2 = calc.Multiply(7); // using default parameter

            Console.WriteLine("Addition Result: " + addResult);
            Console.WriteLine("Multiplication (6 * 4): " + multiplyResult1);
            Console.WriteLine("Multiplication (7 * default = 1): " + multiplyResult2);

            Console.ReadLine();

            // task 3 paramater types
            ParameterDemo paramTypes = new ParameterDemo();

            int value = 20;
            paramTypes.Increase(ref value);
            Console.WriteLine("After Increase (ref): " + value);

            string fullName;
            paramTypes.GetFullName(out fullName);
            Console.WriteLine("Full Name (out): " + fullName);

            int sum = paramTypes.SumAll(5, 10, 15);
            Console.WriteLine("SumAll (params): " + sum);

            //task 4 Constructors
            
                Player p1 = new Player();
                Console.WriteLine("Player Name: " + p1.playerName); 
                Console.WriteLine("Level: " + p1.level);            
                Console.WriteLine("Health: " + p1.health);          
                Console.WriteLine();

                // Using parameterized constructor
                Player p2 = new Player("Pawal", 5, 100);
                Console.WriteLine("Player Name: " + p2.playerName);
                Console.WriteLine("Level: " + p2.level);
                Console.WriteLine("Health: " + p2.health);

                Console.ReadLine();

            // Task 5 Enums and Records
            Console.Write("Enter the day : ");
            string day = Console.ReadLine();

            DayType type;

            if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                type = DayType.Weekend;
            }
            else
            {
                type = DayType.Weekday;
            }

            Console.WriteLine("It is: " + type);
            Console.WriteLine();

            // Record Part
            Book book1 = new Book("C#", "John Doe", 599.99);

            Book book2 = book1 with { title = "Advanced C#", price = 799.99 };

            Console.WriteLine("First Book Object:");
            Console.WriteLine(book1);

            Console.WriteLine();

            var (title, author, price) = book2;

            Console.WriteLine("Deconstructed Second Book Object:");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Price: " + price);

            // task 6
            DebugPercentage dp = new DebugPercentage();
            dp.Run();

        }
    }
}
