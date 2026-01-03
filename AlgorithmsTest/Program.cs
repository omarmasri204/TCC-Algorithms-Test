using System.Globalization;

namespace AlgorithmsTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("===========================================================================");
            Console.WriteLine("Algorithms Test - Linked List & Tree For Extra Marks - By Omar Khalid Masri");
            Console.WriteLine("===========================================================================");
            Console.WriteLine("Choose mode:");
            Console.WriteLine("  1) Doubly Linked List");
            Console.WriteLine("  2) Binary Search Tree (Extra Marks)");
            Console.Write("Enter choice (1 or 2): ");

            string mode = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            if (mode == "2")
                RunTreeMode();
            else
                RunLinkedListMode();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void RunLinkedListMode()
        {
            DoublyLinkedList list = new DoublyLinkedList();

            Console.WriteLine("Doubly Linked List Mode");
            Console.WriteLine("-----------------------");
            Console.WriteLine("Enter 5 students.");
            Console.WriteLine();

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Student " + i + "/5");
                Student s = ReadStudentFromUser();
                list.AddLast(s);
                Console.WriteLine("Saved");
                Console.WriteLine("-----------------------");
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("  1) Display all students");
                Console.WriteLine("  2) Sort by name (A to Z) - Bubble Sort");
                Console.WriteLine("  3) Sort by average (low to high) - Bubble Sort");
                Console.WriteLine("  4) Search by average (recursive search)");
                Console.WriteLine("  5) Add new student at the beginning");
                Console.WriteLine("  6) Add new student at the end");
                Console.WriteLine("  0) Exit");
                Console.Write("Choose: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                if (choice == "1")
                {
                    list.Print();
                }
                else if (choice == "2")
                {
                    list.BubbleSortByName();
                    Console.WriteLine("Sorted by name (A to Z).");
                    Console.WriteLine("Please display all students to see the result.");
                    Console.WriteLine("-----------------------");

                }
                else if (choice == "3")
                {
                    list.BubbleSortByAverage();
                    Console.WriteLine("Sorted by average (low to high).");
                    Console.WriteLine("Please display all students to see the result.");
                    Console.WriteLine("-----------------------");
                }
                else if (choice == "4")
                {
                    Console.Write("Enter target average (example: 85): ");
                    double target = ReadDouble();

                    var found = list.SearchByAverageRecursive(target);

                    Console.WriteLine();
                    if (found.Count == 0)
                    {
                        Console.WriteLine("No students found with that average.");
                    }
                    else
                    {
                        Console.WriteLine("Found students:");
                        for (int i = 0; i < found.Count; i++)
                            Console.WriteLine("  " + found[i]);
                    }
                }
                else if (choice == "5")
                {
                    Console.WriteLine("Enter the new student to add at the beginning:");
                    list.AddFirst(ReadStudentFromUser());
                    Console.WriteLine("Added at the beginning.");
                    Console.WriteLine("Please display all students to see the result.");
                    Console.WriteLine("-----------------------");
                }
                else if (choice == "6")
                {
                    Console.WriteLine("Enter the new student to add at the end:");
                    list.AddLast(ReadStudentFromUser());
                    Console.WriteLine("Added at the end.");
                    Console.WriteLine("Please display all students to see the result.");
                    Console.WriteLine("-----------------------");
                }
                else if (choice == "0")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.");
                }
            }
        }

        static void RunTreeMode()
        {
            StudentTree tree = new StudentTree();

            Console.WriteLine("Binary Search Tree Mode (Extra Marks)");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Enter 5 students first (you can insert more later).");
            Console.WriteLine();

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Student " + i + "/5");
                Student s = ReadStudentFromUser();
                tree.Insert(s);
                Console.WriteLine("Inserted");
                Console.WriteLine("-----------------------");
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("  1) Display students (in-order by name)");
                Console.WriteLine("  2) Insert new student");
                Console.WriteLine("  3) Display students with average > 85");
                Console.WriteLine("  4) Delete student by number");
                Console.WriteLine("  0) Exit");
                Console.Write("Choose: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                if (choice == "1")
                {
                    tree.PrintInOrder();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Enter new student:");
                    tree.Insert(ReadStudentFromUser());
                    Console.WriteLine("Inserted.");
                    Console.WriteLine("Please display all students to see the result.");
                    Console.WriteLine("-----------------------");
                }
                else if (choice == "3")
                {
                    tree.PrintAboveAverage(85);
                }
                else if (choice == "4")
                {
                    Console.Write("Enter student number to delete: ");
                    int num = ReadInt();

                    bool deleted = tree.DeleteByNumber(num);
                    Console.WriteLine(deleted ? "Deleted successfully." : "Student number not found.");
                }
                else if (choice == "0")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.");
                }
            }
        }

        static Student ReadStudentFromUser()
        {
            Console.Write("Student Number (integer): ");
            int number = ReadInt();

            Console.Write("Full Name: ");
            string name = (Console.ReadLine() ?? "").Trim();
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Name cannot be empty. Full Name: ");
                name = (Console.ReadLine() ?? "").Trim();
            }

            Console.Write("Governorate: ");
            string gov = (Console.ReadLine() ?? "").Trim();
            while (string.IsNullOrWhiteSpace(gov))
            {
                Console.Write("Governorate cannot be empty. Governorate: ");
                gov = (Console.ReadLine() ?? "").Trim();
            }

            Console.Write("Exam 1 mark (0 - 100): ");
            double exam1 = ReadDouble(0, 100);

            Console.Write("Exam 2 mark (0 - 100): ");
            double exam2 = ReadDouble(0, 100);

            Student student = new Student(number, name, gov, exam1, exam2);

            Console.WriteLine("Computed Average = " + student.Average.ToString("0.##") + ", Grade = " + student.Grade);
            return student;
        }

        static int ReadInt()
        {
            while (true)
            {
                string s = (Console.ReadLine() ?? "").Trim();
                int v;
                if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v))
                    return v;

                Console.Write("Invalid integer. Try again: ");
            }
        }

        static double ReadDouble(double? min = null, double? max = null)
        {
            while (true)
            {
                string s = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                double v;
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                {
                    if (min.HasValue && v < min.Value)
                    {
                        Console.Write("Value must be >= " + min.Value + ". Try again: ");
                        continue;
                    }
                    if (max.HasValue && v > max.Value)
                    {
                        Console.Write("Value must be <= " + max.Value + ". Try again: ");
                        continue;
                    }
                    return v;
                }

                Console.Write("Invalid number. Try again: ");
            }
        }
    }

}