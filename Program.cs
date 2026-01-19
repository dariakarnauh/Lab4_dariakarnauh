using System;

public class SLNode
{
    public int Data { get; set; }
    public SLNode Next { get; set; }

    public SLNode(int data)
    {
        Data = data;
        Next = null;
    }
}

public class LinkedList
{
    public SLNode Head { get; set; }

    public void AddBeforeFirstOdd(int val)
    {
        SLNode newNode = new SLNode(val);

        if (Head == null || Head.Data % 2 != 0)
        {
            newNode.Next = Head;
            Head = newNode;
            return;
        }

        SLNode curr = Head;

        while (curr.Next != null && curr.Next.Data % 2 == 0)
        {
            curr = curr.Next;
        }

        newNode.Next = curr.Next;
        curr.Next = newNode;
    }
}

class Program
{
    static void Main()
    {
        LinkedList list = new LinkedList();

        list.Head = new SLNode(2);
        list.Head.Next = new SLNode(6);
        list.Head.Next.Next = new SLNode(7);
        list.Head.Next.Next.Next = new SLNode(4);

        Console.WriteLine("Початковий список:");
        SLNode temp = list.Head;
        while (temp != null)
        {
            Console.Write(temp.Data + " ");
            temp = temp.Next;
        }

        Console.WriteLine();
        Console.Write("Введіть число: ");
        int x = int.Parse(Console.ReadLine());

        list.AddBeforeFirstOdd(x);

        Console.WriteLine("Новий список:");
        temp = list.Head;
        while (temp != null)
        {
            Console.Write(temp.Data + " ");
            temp = temp.Next;
        }
    }
}
