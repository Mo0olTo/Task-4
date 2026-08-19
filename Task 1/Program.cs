namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter Your Name : ");
            string studentName = Console.ReadLine();

            Console.Write("Please Enter your Age : ");
            int studentAge = int.Parse(Console.ReadLine());

            Console.Write("Grade 1 : ");
            int grade1 = int.Parse(Console.ReadLine());

            Console.Write("Grade 2 : ");
            int grade2 = int.Parse(Console.ReadLine());

            Console.Write("Grade 3 : ");
            int grade3 = int.Parse(Console.ReadLine());



            int totalGrades = grade1 + grade2 + grade3;

            double average = totalGrades / 3.0;

            string result = "";
            switch (average)
            {
                case >= 50:
                    result = "Passed";
                    break;

                case < 50:
                    result = "Failed";
                    break;


            }

            string studentAgeCategory = "";
            switch (studentAge)
            {

                case >= 18:
                    studentAgeCategory = "Adult";
                    break;
                default:
                    studentAgeCategory = "Minor";
                    break;
            }


            Console.WriteLine("\n \n");
            Console.WriteLine("          Student Information");
            Console.WriteLine("\n");
            Console.WriteLine($"Student Name : {studentName}");
            Console.WriteLine($"Age          : {studentAge} ({studentAgeCategory})");
            Console.WriteLine("\n");
            Console.WriteLine($"Total grades : {totalGrades}");
            Console.WriteLine($"Average      : {average:F2}");
            Console.WriteLine("\n");
            Console.WriteLine($"Status       : {result}");
        }
    }
}
