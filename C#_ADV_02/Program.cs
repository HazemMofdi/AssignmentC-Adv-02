using System.Collections;

namespace C__ADV_02
{
    internal class Program
    {
        #region Q3
        public static void ReverseQueue<T>(Queue<T> queue)
        {
            Stack<T> stack = new Stack<T>();
            while (queue.Count > 0)
                stack.Push(queue.Dequeue());

            while (stack.Count > 0)
                queue.Enqueue(stack.Pop());
        }
        #endregion

        #region Q5
        public static void RemoveDuplicate<T>(ref T[] arr)
        {
            HashSet<T> set = new HashSet<T>(arr);
            arr = set.ToArray();
        }
        #endregion

        #region Q6
        public static void RemoveOdd(ArrayList arr)
        {
            for (int i = 0; i < arr.Count; i++)
            {
                if (arr[i] is int n)
                {
                    if (n % 2 != 0)
                        arr.RemoveAt(i);
                }
            }
        }
        #endregion

        #region Q8
        public static Stack<int> StackPush(int[] collection)
        {
            Stack<int> stack = new Stack<int>();
            foreach (int item in collection)
                stack.Push(item);

            return stack;
        }
        #endregion
        static void Main(string[] args)
        {
            #region Q1
            /*1. Given an array  consists of  numbers with size N and number of queries,
             * in each query you will be given an integer X,
             * and you should print how many numbers in array that is greater than  X.
                Ex:
                Input
                3 3                    //Size of array , number of queries
                11 5 3             //Array 
                1                      //Query1
                5                     //Query2
                13                  //Query 3
                Output
                3                   //11,5,3
                1                  //11
                0                   
                */

            //int size;
            //do
            //{
            //    Console.WriteLine("Enter Array Size: ");
            //} while (!int.TryParse(Console.ReadLine(), out size));

            //int queries;
            //do
            //{
            //    Console.WriteLine("Enter Queries Number: ");
            //} while (!int.TryParse(Console.ReadLine(), out queries));

            //int[] arr = new int[size];
            //Console.WriteLine("Enter Array Elements: (ex: 1 2 3)");
            //arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //while (queries > 0)
            //{
            //    int count = 0;
            //    int num;
            //    do
            //    {
            //        Console.WriteLine("Enter a number: ");
            //    } while (!int.TryParse(Console.ReadLine(), out num));

            //    for (int i = 0; i < size; i++)
            //    {
            //        if (arr[i] > num)
            //            ++count;
            //    }
            //    Console.WriteLine(count);
            //    --queries;
            //}
            #endregion

            #region Q2
            /*2. Given a number N and an array of N numbers. Determine if it's
             *   palindrome or not.
                    Ex:
                    Input:
                    5
                    1 3 2 3 1
                    Output:
                    YES
                    */

            //int size;
            //do
            //{
            //    Console.WriteLine("Enter Array Size: ");
            //} while (!int.TryParse(Console.ReadLine(), out size));

            //int[] arr = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    int n;
            //    do
            //    {
            //        Console.Write($"Enter Array Element {i + 1}: ");
            //    } while (!int.TryParse(Console.ReadLine(), out n));
            //    arr[i] = n;
            //}

            //bool palindrom = true;
            //for (int i = 0; i < arr.Length / 2; i++)
            //{
            //    if (arr[i] != arr[size - i - 1])
            //    {
            //        palindrom = false;
            //        break;
            //    }
            //}

            //if (palindrom)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");
            #endregion

            #region Q3
            /*3. Given a Queue, implement a function to reverse the elements
             * of a queue using a stack.*/

            //Queue<int> queue = new Queue<int>([1, 2, 3]);
            //ReverseQueue(queue);
            //foreach (int n in queue)
            //    Console.WriteLine(n);
            #endregion

            #region Q5
            /*5. Given an array, implement a function to remove duplicate elements
             * from an array.*/

            //int[] arr = { 1, 2, 3, 3, 2, 1, 5, 6, 7 };
            //RemoveDuplicate(ref arr);
            //foreach (var item in arr)
            //    Console.WriteLine(item);
            #endregion

            #region Q6
            /*6. Given an array list , implement a function to remove all
             * odd numbers from it.*/

            //ArrayList arr = new ArrayList { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //RemoveOdd(arr);
            //foreach (var i in arr)
            //    Console.WriteLine(i);
            #endregion

            #region Q8
            /*8. Create a function that pushes a series of integers onto a stack.
             * Then, search for a target integer in the stack. If the target is found,
             * print a message indicating that the target was found how many elements
             * were checked before finding the target (“Target was found successfully
             * and the count = 5”). If the target is not found, print a message
             * indicating that the target was not found(“Target was not found”).*/


            //Stack<int> st = StackPush([1, 2, 3, 4, 5]);

            //int target;
            //do
            //{
            //    Console.WriteLine("Enter number to search for: ");
            //} while (!int.TryParse(Console.ReadLine(), out target));

            //int count = 1;
            //bool found = false;
            //foreach (int item in st)
            //{
            //    if (item == target)
            //    {
            //        found = true;
            //        break;
            //    }
            //    count++;
            //}
            //if (found)
            //    Console.WriteLine($"Target was found successfully and the count = {count}");
            //else
            //    Console.WriteLine($"Target was not found");
            #endregion

            #region Q11
            /*11. Given a queue reverse first K elements of a queue, keeping the
             * remaining elements in the same order 
                    Ex : 
                    Input : 
                    [1 , 2 , 3 , 4 ,5]
                    K = 3
                    Output :
                    [3 , 2 , 1 , 4 ,5]
                    */

            Queue<int> queue = new Queue<int>([1, 2, 3, 4, 5]);
            int k = 3;
            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }
            while (stack.Count > 0)
                queue.Enqueue(stack.Pop());

            for (int i = 0; i < queue.Count - k; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }

            foreach (int item in queue)
                Console.Write($"{item}, ");
            #endregion
        }
    }
}
