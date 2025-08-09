using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catt
{
    class Program
    {
        static void Main(string[] args)
        {
            string cat = ("The domestic cat is a small, typically furry carnivorous mammal. They are often called house cats");
            Console.WriteLine(cat.Replace("cat", "dog"));
            Console.WriteLine(cat.Length);
            Console.WriteLine(cat.Substring(65, 31));
            Console.WriteLine(cat);
            Console.WriteLine(cat.Insert(64, "There are a number of different breeds"));
            Console.WriteLine(cat);
            Console.WriteLine(cat.Remove(63));
            Console.WriteLine(cat);
            char delimiter = ' ';
            string[] substrings = cat.Split(delimiter);  
            foreach ( var word in substrings)
            {
                Console.WriteLine(word);
            }
            Console.WriteLine("The original string is - {0}", cat); 
            Console.ReadLine();         
        } 
        
    }
}
