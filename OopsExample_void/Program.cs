using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample_void
{
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass  objectname=new myclass();//this is the creation of object.
            //to call the class methods for use (objectname.methodname(parametes pass);
            objectname.display();//each statement ending ; is mandatory.otherwise it will throw the error.
            objectname.Add(10, 20);//10,20 are the values we are passing to method variables
            //the above methods are void methods.it doesnot return any value.due to that i will not store any other variable
        }
    }
}
