using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Box<int> intBox = new Box<int>();
            intBox.Put(42);
            Console.WriteLine($"Число в коробке: {intBox.Get()}");

            Box<string> stringBox = new Box<string>();
            stringBox.Put("Hello");
            Console.WriteLine($"Строка в коробке: {stringBox.Get()}\n");


            

            int a = 5;
            int b = 10;
            Utils.Swap(ref a, ref b);
            Console.WriteLine($"Числа после Swap: {a}, {b}");

            string s1 = "Hello";
            string s2 = "World";
            Utils.Swap(ref s1, ref s2);
            Console.WriteLine($"Строки после Swap: {s1}, {s2}\n");


            

            Pair<int, string> pair = new Pair<int, string>(5, "Hello");
            Console.WriteLine($"Первое значение: {pair.First}, Второе значение: {pair.Second}");

            Console.ReadLine();
        }
    }

    

    public class Box<T>
    {
        private T _item;

        public void Put(T item)
        {
            _item = item;
        }

        public T Get()
        {
            return _item;
        }
    }

    public static class Utils
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }

    

    public class Pair<T1, T2>
    {
        public T1 First;
        public T2 Second;

        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }
    }
}