using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    class Complex
    {
        float real, img;
        public Complex(float real,float img)
        {
            this.real = real;
            this.img = img;


        }
        public Complex()
        {
            real=0.0f;
            img=0.0f;
        }
        public static Complex operator + ( Complex c1,Complex c2)
        {
            Complex c3 = new Complex();
            c3.real = c1.real + c2.real;
            c3.img = c1.img + c2.img;
            return c3;


        }
        public void display()
        {
            if(img>0)
            {
                Console.WriteLine("{0}+{1}i",real,img);
            }
            else
            {
                Console.WriteLine("{0}{1}i",real,img);
            }
        }
    class Program
        {
            static void Main(string[] args)

            {
                Complex c1 = new Complex(5, -2);
                Complex c2 = new Complex(2, 5);
                Complex c3 = c1 + c2;
                Console.Write("Complex c1:");
                c1.display();
                Console.Write("Complex c2:"); 
                c2.display();
                Console.Write("Sum"); 
                c3.display();



            }
        }
    }
}
