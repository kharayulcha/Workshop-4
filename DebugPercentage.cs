namespace week4Workshop
{
    internal class DebugPercentage
    {
        public void Run()
        {
            Console.Write("Enter marks: ");
            bool isMarksValid = int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total marks: ");
            bool isTotalValid = int.TryParse(Console.ReadLine(), out int total);

            if (!isMarksValid || !isTotalValid)
            {
                Console.WriteLine("Invalid input! Please enter valid integers.");
                return;
            }

            
            double percentage = (double)marks / total * 100;  // FIXED: cast to double
           

            Console.WriteLine("Percentage = " + percentage);
        }
    }
}
