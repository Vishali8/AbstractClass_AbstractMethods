using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass_AbstractMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creating Child class instance
            absChild absChild = new absChild();
            //Creating abstract class reference pointing to child class object
            absParent absParent = absChild;
            //Accessing methods using reference
            absParent.add(5,6);
            absParent.sub(7,8);
            absParent.Mul(9,31);
            absParent.Div(9, 8);
            //You cannot call the Mod method using Parent reference as it is a pure child class method
            //absParent.Mod(9,41);
            absChild.Mod(9, 41);
            Console.ReadKey();

        }
    }
    public abstract class absParent
    {
        public abstract void Mul(int a, int b);
        public abstract void Div(int a, int b);
        public void add(int a, int b)
        {
            Console.WriteLine($"Addition of a and b is {a+b}");
        }
        public void sub(int a, int b)
        {
            Console.WriteLine($"subtraction of a and b is {a-b}");
        }
    }
    public class absChild : absParent
    {
        public override void Mul(int a, int b)
        {

            Console.WriteLine($"Multiplication of a and b is {a*b}");
        }

        public override void Div(int a, int b)
        {
            Console.WriteLine($"Division of a and b is {a / b}");
        }
        public void Mod(int a, int b)
        {
            Console.WriteLine($"Modulation of a and b is {a%b}");
        }
    }
}
