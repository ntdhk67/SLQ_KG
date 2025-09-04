
using StackListQueue;
using System.Security.Cryptography.X509Certificates;

namespace SLQ
{
    public class Program
    {
        public static void Main()
        {
            ListTest();
            Console.WriteLine("==============");
            StackTest();
            Console.WriteLine("==============");
            QueueTest();
        }
        public static void ListTest()
        {
            List_KDH<int> List = new List_KDH<int>();
            List.Add(5);
            List.Add(6);
            List.Add(7);
            List.Add(8);
            List.Add(9);
            Console.WriteLine(List[1]);
            List.Reverse();
            Console.WriteLine(List[1]);
            List.Remove(6);
            Console.WriteLine(List[1]);
            List.RemoveAt(1);
            Console.WriteLine(List[1]);
            List.RemoveAt(1);
            Console.WriteLine(List[1]);
            List.RemoveAt(1);
            List.Add(5);
            List.Add(6);
            List.Add(7);
            List.Add(8);
            List.Add(9);
            Console.WriteLine(List.Contains(6));
            List.Clear();
            Console.WriteLine(List.Contains(6));
        }
        public static void StackTest()
        {
            Stack_KDH<int> stack = new();
            stack.Push(5);
            stack.Push(6);
            stack.Push(7);
            stack.Push(8);
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Contains());
            stack.Clear();
            Console.WriteLine(stack.Contains());
            stack.Push(9);
            Console.WriteLine(stack.Peek());
            stack.Clear();
            stack.Push(10);
            stack.Push(11);
            stack.Push(12);
            stack.Push(13);
            stack.RESIZE(1);
            Console.WriteLine(stack.Peek());
        }
        public static void QueueTest()
        {
            Queue_KDH<int> queue = new();
            queue.Enqueue(5);
            queue.Enqueue(6);
            queue.Enqueue(7);
            queue.Enqueue(8);
            queue.Enqueue(9);
            Console.WriteLine(queue.Dequeue());
            Console.WriteLine(queue.Dequeue());
            Console.WriteLine(queue.Peek());
            Console.WriteLine(queue.Contains(8));
            queue.Clear();
            Console.WriteLine(queue.Contains(8));
            queue.Enqueue(5);
            queue.Enqueue(6);
            queue.Enqueue(7);
            queue.Enqueue(8);
            queue.Enqueue(9);
            Console.WriteLine(queue.Peek());
            queue.RESIZE(1);
            Console.WriteLine(queue.Peek());
        }
    }

    

}