using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsTest
{
    public class StudentTree
    {
        public class Node
        {
            public Student Data { get; set; }
            public Node Left { get; set; }
            public Node Right { get; set; }

            public Node() { }

            public Node(Student data)
            {
                this.Data = data;
            }
        }

        public Node Root { get; set; }

        public void Insert(Student student)
        {
            Root = Insert(Root, student);
        }

        private Node Insert(Node root, Student student)
        {
            if (root == null)
                return new Node(student);

            int cmp = string.Compare(student.FullName, root.Data.FullName, StringComparison.OrdinalIgnoreCase);

            if (cmp < 0)
                root.Left = Insert(root.Left, student);
            else if (cmp > 0)
                root.Right = Insert(root.Right, student);
            else
            {
                // Same name => tie-break by number
                if (student.Number < root.Data.Number)
                    root.Left = Insert(root.Left, student);
                else
                    root.Right = Insert(root.Right, student);
            }

            return root;
        }

        public void PrintInOrder()
        {
            if (Root == null)
            {
                Console.WriteLine("Tree is empty.");
                return;
            }

            Console.WriteLine("Students in BinarySearchTree (in-order by name):");
            PrintInOrder(Root);
            Console.WriteLine();
        }

        private void PrintInOrder(Node root)
        {
            if (root == null) return;

            PrintInOrder(root.Left);
            Console.WriteLine("  " + root.Data);
            PrintInOrder(root.Right);
        }

        public void PrintAboveAverage(double EnteredAverage)
        {
            if (Root == null)
            {
                Console.WriteLine("Tree is empty.");
                return;
            }

            Console.WriteLine("Students with average > " + EnteredAverage.ToString("0.##") + ":");
            int count = 0;
            PrintAboveAverage(Root, EnteredAverage, ref count);

            if (count == 0)
                Console.WriteLine("  No students matched this condition.");

            Console.WriteLine();
        }

        private void PrintAboveAverage(Node root, double EnteredAverage, ref int count)
        {
            if (root == null) return;

            PrintAboveAverage(root.Left, EnteredAverage, ref count);

            if (root.Data.Average > EnteredAverage)
            {
                Console.WriteLine("  " + root.Data);
                count++;
            }

            PrintAboveAverage(root.Right, EnteredAverage, ref count);
        }

        // Delete by number:
        // Because the tree is keyed by name, we collect all nodes, remove the target, then rebuild.
        public bool DeleteByNumber(int number)
        {
            List<Student> all = new List<Student>();
            CollectAll(Root, all);

            int before = all.Count;
            all.RemoveAll(s => s.Number == number);

            if (all.Count == before) return false;

            Root = null;
            for (int i = 0; i < all.Count; i++)
                Insert(all[i]);

            return true;
        }

        private void CollectAll(Node root, List<Student> list)
        {
            if (root == null) return;

            CollectAll(root.Left, list);
            list.Add(root.Data);
            CollectAll(root.Right, list);
        }
    }
}