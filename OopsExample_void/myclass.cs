using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample_void
{
    internal class myclass
    {//---this is single line comment(commented code it will not exceuted.)
        /*  --this is multiline comment(commented code it will not exceuted.)
         * 
         */

        /* method synatx:
         accessmodifier returntype methodname(parameters or arguments)
        {
          //statements.
          //except void return type remaing all methods will return the data.(it is rule of oops)

         }

          */
        public void display()//Void method without parameters
        {
            Console.WriteLine("welcome to oops");
            Console.WriteLine("welcome to Satya");
            //void method does not return any value.
        }
        public void Add(int a, int b)//Void method with parameters(method varaibles or local variabes)
        {//(int a, int b)=>we called (method varaibles or local variabes)
            int c = a + b;
            Console.WriteLine("Addition result is:" + c);
            //void method does not return any value.
        }
    }
}
