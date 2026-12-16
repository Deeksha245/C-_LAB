using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number");
            int x = int.Parse(Console.ReadLine());
            object o = x;
            Console.WriteLine("Integer value is converted to Boxing");
            int y = (int) o;
            Console.WriteLine("Integer value is Unboxed");
            try
            {
                float z= (float) o;

            }
            catch(InvalidCastException e)
            {
                Console.Write(e.Message);
            }

        }
    }
}
