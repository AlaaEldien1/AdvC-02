using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace AdvC_02
{
    internal class Program
    {
        static void ReverseQueue(Queue<int> q) {
            Stack<int> stack = new Stack<int>();
            while (q.Count > 0)
            
                stack.Push(q.Dequeue());
            
            while (stack.Count > 0)
                q.Enqueue(stack.Pop());

        }
        static bool IsBalanced(string s)
        {
            if (s == null) throw new ArgumentNullException("s");
            Stack<char> stack = new Stack<char>();
            foreach (char ch in s)
            {
                if(ch == '[' || ch=='{'|| ch =='(' )
                    stack.Push(ch);
                else if(ch == '}' || ch == ']' || ch == ')')
                {
                    if(stack.Count == 0 )
                        return false;
                    char top  = stack.Pop();
                    if(ch == '}' && top!='{' || ch ==')' && top !='(' || ch == ']' && top != '[' )
                        return false;
                }
            }
            return stack.Count == 0;
        }
        static int[] RemoveDublicate(int[] array )
        {
            HashSet<int> set = new HashSet<int>(array);
            return set.ToArray();
        }
        static void RemoveOddNumbers(ArrayList list) { 
         for (int i = list.Count -1 ; i>=0; i--)
            {
                int num =(int) list[i];
                if (num %2 !=0)
                {
                    list.RemoveAt(i);
                }
            }

        }
        static void PushAndSearch(Stack<int> stack, int[] array, int target)
        {
            int count = 0;
            bool found = false;
            foreach (int i in array)
                stack.Push(i);

            while (stack.Count != 0)
            {
                int result = stack.Pop();
                count++;

                if (result == target)
                {
                    Console.WriteLine($"Target was found successfully and the count is {count}");
                    found = true;
                    break;
                }
            }

            if (!found)
                Console.WriteLine("Target wasn't found");

            stack.Clear();
            foreach (int i in array)
                stack.Push(i);
        }
        static List<int> FindIntersection(int[] array1, int[] array2)
        {
            List<int> result = new List<int>();
            Dictionary<int, int> freq = new Dictionary<int, int>();
            foreach (int i in array1)
            {
                if (freq.ContainsKey(i))
                    freq[i]++;
                else
                    freq[i] = 1;
            }
            foreach (int i in array2)
            {
                if (freq.ContainsKey(i) && freq[i] > 0)
                {
                    result.Add(i);
                    freq[i]--;
                }
            }
            return result;
        }
        static void Main(string[] args)
        {
            #region 1
            // Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.

            //Console.WriteLine("enter the array size ");
            //int size = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter the queries count ");
            //int count = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter the array elements ");
            //int[] array = new int[size];
            //for (int i = 0; i < size; i++)
            //    array[i] = int.Parse(Console.ReadLine());
            //for (int i = 0; i < count; i++)
            //{
            //    Console.WriteLine($"enter the query number {i + 1} ");
            //    int x = int.Parse(Console.ReadLine());
            //    int greaterCount = 0;
            //    for (int j = 0; j < size; j++)
            //    {
            //        if (array[j] > x)
            //            greaterCount++;
            //    }
            //    Console.WriteLine($"number of great elements {greaterCount}");

            //}
            #endregion
            #region 2
            //Given a number N and an array of N numbers. Determine if it's palindrome or not.
            //Console.WriteLine("enter the arry size");
            //int size = int.Parse(Console.ReadLine());

            //Console.WriteLine("enter array elments ");
            //int[] array = Console.ReadLine().Split().Select(int.Parse).ToArray();
            //bool isPalindrome = true;
            //for (int i = 0; i < size/2 ; i++)
            //{
            //    if (array[i] != array[size - i - 1])
            //    {
            //        Console.WriteLine("NO");
            //        isPalindrome = false;
            //        break;
            //    }

            //}
            //if (isPalindrome)
            //    Console.WriteLine("YES");
            #endregion
            #region 3
            //Given a Queue, implement a function to reverse the elements of a queue using a stack.
            // Queue<int> q = new Queue<int>();
            //q.Enqueue(10);
            //q.Enqueue(20);
            //q.Enqueue(30);
            //q.Enqueue(40);
            //Console.WriteLine("Original Queue:  " );
            //foreach(int i in q) Console.WriteLine(i);
            //ReverseQueue(q);
            //Console.WriteLine("After the reverse : ");
            //foreach (int i in q) Console.WriteLine(i);

            #endregion
            #region 4
            //4. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //Console.WriteLine(IsBalanced("()"));      
            #endregion
            #region 5
            //Given an array, implement a function to remove duplicate elements from an array.
            //  int[] array = { 1, 2, 3, 4,3,4 };
            //int [] result =  RemoveDublicate(array);
            // foreach (int i in result)
            //     Console.WriteLine(i);
            #endregion
            #region 6
            //6. Given an array list , implement a function to remove all odd numbers from it.
            //ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            //RemoveOddNumbers(list);
            //foreach (int n in list)
            //    Console.WriteLine(n); 
            #endregion
            #region 7
            // Implement a queue that can hold different data types. And insert the following data:queue.Enqueue(1)queue.Enqueue(“Apple”)queue.Enqueue(5.28)
            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //    Console.WriteLine(item);
            #endregion
            #region 8
            //Create a function that pushes a series of integers onto a stack. Then, search for a target integer in the stack. If the target is found, print a message indicating that the target was found how many elements were checked before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).
            //Stack<int> stack = new Stack<int>();
            //int[] array = { 1, 2, 3, 4, 5 };
            //Console.WriteLine("enter the target");
            //int target = int.Parse(Console.ReadLine());
            //PushAndSearch(stack , array, target);

            #endregion
            #region 9
            //Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.
            //int[] arr1 = { 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4 };
            //var result = FindIntersection(arr1, arr2);
            //Console.WriteLine(string.Join(",", result));
            #endregion
            #region 10
            //Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.

            #endregion
        }
    }
}
