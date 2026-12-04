using System;
using System.Runtime.Serialization.Formatters;
using System.Threading;

namespace Chapter03Workshop
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Ready for Chapter 3");

            // ตรวจสอบผลสอบด้วย if/else
            Console.Write("Score (0-100): ");
            int score = int.Parse(Console.ReadLine()!);
            if (score >= 50)
            {
                Console.WriteLine("Pass");
            }
            else
            {
                Console.WriteLine("Fail");
            }

            // ตัดเกรดหลายระดับ
            Console.Write( "Score (0-100) : " );
            int Score = int.Parse(Console.ReadLine()!);
            string grade ;

            if (Score >= 80)
            {
                grade = "A";
            }
            else if (Score >= 70)
            {
                grade = "B";
            }
            else if (Score >= 60)
            {
                grade = "C";
            }
            else if (Score >= 50)
            {
                grade = "D";
            }
            else
            {
                grade = "F";
            }
            Console.WriteLine($"Grade: {grade}");

            // ตรวจสอบสิทธิ์ส่วนลดด้วย
            Console.Write( "Purchase amount: " );
            decimal amount = decimal.Parse(Console.ReadLine()!);
            Console.Write( "Membership (Y/N): " );
            string? member = Console.ReadLine() ;
            bool isMember = member?.ToUpper() == "Y";
            decimal discount = 0 ;

            if (amount >= 0 )
            {
                if( (isMember && amount >= 1000) || amount >= 2000)
                {
                    discount = amount * 0.10m;
                }
                Console. WriteLine($"Discount: {discount:F2}") ;
                Console. WriteLine($"Net: {amount - discount:F2}");
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }

            // เครื่องคิดเลขด้วย switch/case
            Console.WriteLine( "1. Add 2. Subtract");
            Console.Write( "Choice: " );
            string? choice = Console.ReadLine() ;
            if (choice == "1" || choice == "2")
            {
                Console.Write("First number: ");
                int first = int.Parse(Console.ReadLine()!);
                Console.Write("Second number: ");
                int second = int.Parse(Console.ReadLine()!);
                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"Result: {first + second}");
                        break;
                    case "2":
                        Console.WriteLine($"Result: {first - second}");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }

            // คำนวณผลรวมด้วย for loop
            Console.Write( "Enter n (1-1000) : " );
            int n = int.Parse(Console.ReadLine()!);
            if (n < 1 || n > 1000)
            {
                Console.WriteLine( "Invalid n");
                return;
            }
            int total = 0;
            for (int i = 1; i <= n; i++)
            {
                total = total + i;
            }
            Console.WriteLine($"Total: {total}");

            // คำนวณผลรวมและแสดงผลรวมสะสมด้วย for loop ต่อ
             Console.Write( "Enter n (1-1000) : " );
            int n = int.Parse(Console.ReadLine()!);
            if (n < 1 || n > 1000)
            {
                Console.WriteLine( "Invalid n");
                return;
            }
            int total = 0;
            int[] totals = new int[n];
            for (int i = 1; i <= n; i++)
            {
                total = total + i;
                totals[i - 1] = total;
            }

            Console.Write("i\t");
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"{i}\t");
            }
            Console.WriteLine();

            Console.Write("total\t");
            foreach (int runningTotal in totals)
            {
                Console.Write($"{runningTotal}\t");
            }
            Console.WriteLine();


            // ตรวจสอบผลรวมด้วย while loop
            int score;
            Console.Write("Score (0-100): ");
            string? input = Console.ReadLine();
            while (!int.TryParse(input, out score) || score < 0 || score > 100)
            {
                if (input == null)
                {
                    return;
                }
                Console .Write( "Invalid; try again: " );
                input = Console.ReadLine();

            }
            Console.WriteLine($"Accepted: {score}" ) ;

            // แสดงเมนูซ้ำด้วย do/while loop
            string? choice ;
            do
            {
                Console.WriteLine( "1. Hello 0. Exit") ;
                Console.Write( "Choice: " );
                choice = Console.ReadLine();
                if (choice == null)
                {
                    return;
                }
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Hello");
                        break;
                    case "0":
                        Console.WriteLine("Goodbye");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            } while (choice != "0");
            
            // หยุดและข้ามรอบด้วย break และ continue
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Check {i}" ) ;
                if (i == 4)
                {
                    Console.WriteLine("Found 3");
                    break;
                }
            }
            Console.WriteLine("Odd : ");
            for (int i = 1; i <=5 ; i++)
            {
                if (i % 2 == 0)
                {
                    continue;
                }
                Console .Write($"{i} ") ;
            }
            Console.WriteLine();
       
            // ตารางสูตรคูณด้วย loop ซ้อน
            int size = 4;
            for (int row =1; row <= size; row++ )
            {
                for (int column= 1; column <= size; column++)
                {
                    Console.Write($"{row * column,4}");
                }
                Console.WriteLine();
            }
            

            // โจทย์บูรณาการ: Student Score Analyzer

            string? choice;
            do
            {
                Console.WriteLine("1. Individual grade");
                Console.WriteLine("2. Class summary");
                Console.WriteLine("3. Number table");
                Console.WriteLine("4. Search and odd IDs");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                    {
                        Console.Write("Score (0-100): ");
                        int score = int.Parse(Console.ReadLine()!);
                        string grade;

                        if (score >= 80)
                        {
                            grade = "A";
                        }
                        else if (score >= 70)
                        {
                            grade = "B";
                        }
                        else if (score >= 60)
                        {
                            grade = "C";
                        }
                        else if (score >= 50)
                        {
                            grade = "D";
                        }
                        else
                        {
                            grade = "F";
                        }

                        Console.WriteLine($"Grade: {grade}");
                        break;
                    }

                    case "2":
                    {
                        Console.Write("Student count (1-30): ");
                        if (!int.TryParse(Console.ReadLine(), out int studentCount) || studentCount < 1 || studentCount > 30)
                        {
                            Console.WriteLine("Invalid student count");
                            break;
                        }
                        int total = 0;
                        int passed = 0;
                        int minScore = 100;
                        int maxScore = 0;
                        for (int i = 0; i < studentCount; i++)
                        {
                            int score;
                            while (true)
                            {
                                Console.Write($"Score for student {i + 1} (0-100): ");
                                string? input = Console.ReadLine();
                                if (input == null)
                                {
                                    return;
                                }

                                if (int.TryParse(input, out score) && score >= 0 && score <= 100)
                                {
                                    break;
                                }
                                Console.WriteLine("Invalid score; try again.");
                            }

                            total += score;
                            if (score >= 50)
                            {
                                passed++;
                            }

                            if (score < minScore)
                            {
                                minScore = score;
                            }
                            if (score > maxScore)
                            {
                                maxScore = score;
                            }
                        }

                        double average = (double)total / studentCount;
                        Console.WriteLine($"total: {total}");
                        Console.WriteLine($"average: {average:F2}");
                        Console.WriteLine($"passed: {passed}");
                        Console.WriteLine($"min score: {minScore}");
                        Console.WriteLine($"max score: {maxScore}");
                        break;
                    }

                    case "3":
                    {
                            Console.Write("Table size (1-5): ");
                            if (!int.TryParse(Console.ReadLine(), out int size) || size < 1 || size > 5)
                            {
                                Console.WriteLine("Invalid size");
                                break;
                            }
                            for (int row = 1; row <= size; row++)
                            {
                                for (int column = 1; column <= size; column++)
                                {
                                    Console.Write($"{row * column,4}");
                                }
                                Console.WriteLine();
                            }
                            break;
                    }

                    case "4":
                    {
                        Console.Write("Find student ID (1-5): ");
                        if (!int.TryParse(Console.ReadLine(), out int target) || target < 1 || target > 5)
                        {
                            Console.WriteLine("Invalid ID");
                            break;
                        }
                        for (int id = 1; id <= 5; id++)
                        {
                            Console.WriteLine($"Checking ID {id}");
                            if(id == target)
                            {
                                Console.WriteLine($"Found student ID {id}");
                                break;
                            }
                        }
                        Console.WriteLine("Odd student IDs: ");
                        for (int id = 1; id <= 5; id++)
                        {
                            if (id % 2 == 0)
                            {
                                continue;
                            }
                            Console.Write($"{id} ");
                        }
                        Console.WriteLine();
                        break;
                    }
                }
            } while (choice != "0");
        }    
    }
}
