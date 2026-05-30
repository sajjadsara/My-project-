using System;

namespace search_score_of_student
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 3, s, d, f;
            string g;
            bool h = false;
            string[] student = new string[a];
            int[] score = new int[a];
            Console.WriteLine("enter name and score of student");
            g = Console.ReadLine();
            s = int.Parse(Console.ReadLine());
            
                for (f = 0; f < a - 1; f++)
            {
                student[f] = g;
                score[f] = s;
                Console.WriteLine("enter NEXT name and score of student");
                g = Console.ReadLine();
                s = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("what scor do you want?");
            d = int.Parse(Console.ReadLine());
            for (f = 0; f < a; f++)
            {
                if (d == score[f])
                {
                    Console.WriteLine(student[f]);
                    h = true;
                }

            }
            if (h == false)
            {
                Console.WriteLine("Im sory i can't fond that:(");
            }

            Console.WriteLine("thank you for useing me...");
            Console.ReadKey();
        }
    }
}
