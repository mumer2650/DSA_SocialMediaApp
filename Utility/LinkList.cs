using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp.Utility
{
    public class Node<T>
    {
        public T Data { get; set; }

        public Node<T> Next { get; set; }

        public Node() { }

        public Node(T data) { 
            this.Data = data;
            this.Next = null;
        }
    }
    public class LinkList<T>
    {
        public Node<T> head;


        public LinkList () { this.head = null;  }  
        public LinkList(Node<T> head)
        {
            this.head = head;
        }

        public void AddFront(T data)
        {
            if (this.head == null)
            {
                this.head = new Node<T>(data);
            }
            else
            {
                Node<T> newNode = new Node<T>(data);
                newNode.Next = this.head;
                this.head = newNode;
            }
        }

        public void AddLast(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (this.head == null)
            {
                this.head = newNode;
                return;
            }

            Node<T> current = this.head;
            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newNode;
        }

        public void Remove(T value)
        {
            if (this.head == null)
            {
                return;
            }

            if (this.head.Data.Equals(value))
            {
                this.head = head.Next;
                return;
            }

            Node<T> current = this.head;

            while (current.Next != null)
            {
                if (current.Next.Data.Equals(value))
                {

                    current.Next = current.Next.Next;
                    return;
                }
                current = current.Next;
            }
        }
    }
}
