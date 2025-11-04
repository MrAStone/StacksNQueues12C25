namespace StacksNQueues12C25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> myList = new List<int>();
            myList.Add(1);
            myList.Add(2);
            myList.Add(3);
            myList.Add(4);
            Console.WriteLine(myList.Count);
            for(int i = 0;i< myList.Count;i++)
            {
                Console.WriteLine(myList[i]);
            }
            myList.Remove(4);
            myList.RemoveAt(2);

            Queue<int> myQueue = new Queue<int>();
            myQueue.Enqueue(1);
            myQueue.Enqueue(2);
            myQueue.Enqueue(3);
            myQueue.Enqueue(4);
            Console.WriteLine(myQueue.Dequeue());
            Console.WriteLine(myQueue.Dequeue());

            Stack<int> myStack = new Stack<int>();
            myStack.Push(1);
            myStack.Push(2);
            myStack.Push(3);
            myStack.Push(4);
      
            Console.WriteLine(myStack.Pop()); //right hand
            Console.WriteLine(myStack.Peek()); //left hand


        }
    }
}
