using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Systemdefineddefaul
{
    /*
     * When we compile the program with in a class if 
     * programmer did not define any instance constructor then 
     * compiler will generate one default constructor which is called 
     * as system defiend default construcor.
     * 
     *purpose of system defined default constructor:
     *To initalize default values to the instance varibles.
     * 
     */
    class Student
    {
        int sid;
        string sname;
        double sfee;
        internal void StudentDisplay()
        {
            Console.WriteLine("Student id is " + sid);
            Console.WriteLine("Student name is  "+sname);
            Console.WriteLine("Student fee is "+sfee);

        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.StudentDisplay();
        }
    }
}
