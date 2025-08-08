using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton1
{

    public class Single {

        private static Single instance;

        private Single() { 
        
        Console.WriteLine("Single instance created.");
        }

        public static Single getInstance() {
            if (instance == null) {
                instance = new Single();
            }
            return instance;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            Single s1=Single.getInstance();
            Single s2 = Single.getInstance();
            if (s1 == s2) {
                Console.WriteLine("Both instances are the same.");
            } else {
                Console.WriteLine("Instances are different.");
            }
            Console.ReadKey();
        }
    }
}
