namespace CustomerQueueLL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            Node.CustomLinkedList customerQueue = new Node.CustomLinkedList();

            customerQueue.Enqueue( "Alice");
            customerQueue.Enqueue( "Bob");
            customerQueue.Enqueue( "Justin");
            Console.WriteLine("Queue Elements:");
            customerQueue.Display();
            customerQueue.Dequeue();

            Console.WriteLine("Queue Elements after Dequeue once:");
           customerQueue.Display();
            customerQueue.Dequeue();
            customerQueue.Dequeue();
            Console.WriteLine("Queue Elements after Dequeing entire List");
            try {
                customerQueue.Dequeue();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
           

        }
    }
}
