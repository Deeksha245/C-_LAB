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
            int n1=int.Parse(Console.ReadLine());
            int n2 = int.Parse(Console.ReadLine());
            int n3 = int.Parse(Console.ReadLine());
            Console.Write("Enter your name:");
            string value = Console.ReadLine();
            Console.WriteLine("Name:"+value);
            Console.WriteLine("The values are:{0},{1},{2}",n1,n2,n3);
            Console.WriteLine("The Square roots are:{0}:{1}",n1,Math.Sqrt(n1));
            Console.WriteLine("The Square roots are:{0}:{1}",n2,Math.Sqrt(n2));
            Console.WriteLine("The Square roots are:{0}:{1}",n3,Math.Sqrt(n3));
            int sum=n1 + n2 + n3;
            Console.WriteLine("The Sum is:"+sum);
            double avg=sum/3.0;
            Console.WriteLine("The Average is:"+avg);



        }
    }
}
