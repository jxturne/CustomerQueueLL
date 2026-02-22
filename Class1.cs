using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerQueueLL
{
    public class Node
    {
        public Node next;
        public string CustomerName { get; set; }
        public Node(string name)
        {
            CustomerName = name;
            next = null;
        }
        public class CustomLinkedList 
        {
            public Node head;
            public Node tail;
            public CustomLinkedList()
            {
                head = null;
                tail = null;
            }

            public void Enqueue(string name)
            {
                Node newNode = new Node(name);
                if (head == null)
                {
                    head = newNode;
                    tail = newNode;
                }
                else
                {
                    tail.next = newNode;
                    tail = newNode;
                }
            }
            public void Dequeue()
            {
                if (head == null)
                {
                    throw new InvalidOperationException("Queue is empty");
                }
                head = head.next;
                if (head == null)
                {
                    tail = null;
                }
            }
            public void Display()
            {
                Node current = head;
                while(current != null)
                {
                   Console.WriteLine(current.CustomerName);
                    current = current.next;
                }
            }
        }
    }
}
