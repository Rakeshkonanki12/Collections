/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections
{
    public class progarm
    {
        public static void Main(string[] args)
        {
            var names = new HashSet<string>() { "s", "a", "p", "n" };
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}

using System;
using System.Collections.Generic;
namespace Collections
{
    public class progarm
    {
        public static void Main(string[] args)
        {
            var names = new SortedSet<string>();
            names.Add("Sonoo");
            names.Add("Ankit");
            names.Add("peter");
            names.Add("irfan");
            names.Add("Ankit");//will not be added

            //iterate SortedSet elements using FoeEach loop
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}

using System;
using System.Collections.Generic;
namespace Collections
{
    public class progarm
    {
        public static void Main(string[] args)
        {
            var names = new SortedSet<string>() { "Sonoo","Ankit","peter","Irfan"};
            

            //iterate SortedSet elements using FoeEach loop
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}

using System;
using System.Collections.Generic;
public class StackExample
{
    public static void Main(string[] args)
    {
        Stack<string> names = new Stack<string>();
        names.Push("Sonoo");
        names.Push("Ratan");
        names.Push("Peter");
        names.Push("Irfan");
        names.Push("James");
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
        Console.WriteLine("Peek element:" + names.Peek());
        Console.WriteLine("Pop element:" + names.Pop());
        Console.WriteLine("After Pop,Peek element:" + names.Peek());
    }
}

using System;
using System.Collections.Generic;
public class StackExample
{
    public static void Main(string[] args)
    {
        Queue<string> names = new Queue<string>();
        names.Enqueue("Sonoo");
        names.Enqueue("Ratan");
        names.Enqueue("Peter");
        names.Enqueue("Irfan");
        names.Enqueue("James");
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
        Console.WriteLine("Peek element:" + names.Peek());
        Console.WriteLine("Dequeue:" + names.Dequeue());
        Console.WriteLine("After Dequeue,Peek element:" + names.Peek());
    }
}

using System;
using System.Collections.Generic;
public class StackExample
{
    public static void Main(string[] args)
    {
        Stack<string> names = new Stack<string>();
        names.Push("Sonoo");
        names.Push("Ratan");
        names.Push("Peter");
        names.Push("Irfan");
        names.Push("James");
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
        Console.WriteLine("Peek element:" + names.Peek());
        Console.WriteLine("Pop element:" + names.Pop());
        Console.WriteLine("After Pop,Peek element:"' names.Peek());
    }
}       
*/



