using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsTest
{
    public class Node
    {
        public Student Data { get; set; }
        public Node Prev { get; set; }
        public Node Next { get; set; }

        public Node() { }

        public Node(Student data)
        {
            this.Data = data;
        }
    }

    public class DoublyLinkedList
    {
        public Node First { get; set; }
        public Node Last { get; set; }
        public int Count { get; set; }

        // Add at the beginning
        public void AddFirst(Student student)
        {
            Node newNode = new Node(student);

            if (First == null)
            {
                First = newNode;
                Last = newNode;
            }
            else
            {
                newNode.Next = First;
                First.Prev = newNode;
                First = newNode;
            }

            Count++;
        }

        // Add at the end
        public void AddLast(Student student)
        {
            Node newNode = new Node(student);

            if (Last == null)
            {
                First = newNode;
                Last = newNode;
            }
            else
            {
                Last.Next = newNode;
                newNode.Prev = Last;
                Last = newNode;
            }

            Count++;
        }

        // Print list content
        public void Print()
        {
            if (First == null)
            {
                Console.WriteLine("Nothing to print, list is empty!!");
                return;
            }

            Console.WriteLine("Students in the linked list:");
            Node move = First;
            while (move != null)
            {
                Console.WriteLine("  " + move.Data);
                move = move.Next;
            }
            Console.WriteLine();
        }

        // Bubble sort by name (A to Z)
        public void BubbleSortByName()
        {
            if (First == null || First.Next == null)
            {
                Console.WriteLine("Nothing to sort!!");
                return;
            }

            for (Node i = First; i.Next != null; i = i.Next)
            {
                for (Node j = First; j.Next != null; j = j.Next)
                {
                    // Compare names (Asked AI anout the best way and it gave me this:)
                    if (string.Compare(j.Data.FullName, j.Next.Data.FullName, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Student temp = j.Data;
                        j.Data = j.Next.Data;
                        j.Next.Data = temp;
                    }
                }
            }
        }

        // Bubble sort by average (Low to High)
        public void BubbleSortByAverage()
        {
            if (First == null || First.Next == null)
            {
                Console.WriteLine("Nothing to sort!!");
                return;
            }

            for (Node i = First; i.Next != null; i = i.Next)
            {
                for (Node j = First; j.Next != null; j = j.Next)
                {
                    if (j.Data.Average > j.Next.Data.Average)
                    {
                        Student temp = j.Data;
                        j.Data = j.Next.Data;
                        j.Next.Data = temp;
                    }
                }
            }
        }

        // Recursive search
        public List<Student> SearchByAverageRecursive(double targetAverage)
        {
            List<Student> result = new List<Student>();
            SearchByAverageRecursiveCore(First, targetAverage, result);
            return result;
        }

        private static void SearchByAverageRecursiveCore(Node node, double targetAverage, List<Student> result)
        {
            if (node == null)
                return;

            if (node.Data.Average == targetAverage)
                result.Add(node.Data);

            SearchByAverageRecursiveCore(node.Next, targetAverage, result);
        }

    }
}
