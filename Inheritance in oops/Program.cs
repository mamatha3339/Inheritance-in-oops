using Inheritance_in_oops;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication.ExtendedProtection.Configuration;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_in_oops
{
    class branch
    {
        int bid;
        string branchname;
        string baddress;
        public branch(int bid, string branchname, string baddress)
        {
            this.bid = bid;
            this.branchname = branchname;
            this.baddress = baddress;
        }
        public void branchdisplay()
        {
            Console.WriteLine("branch id is" + bid);
            Console.WriteLine("branch name is" + branchname);
            Console.WriteLine("branch address is" + baddress);
        }
    }
    class Student : branch
    {
        int sid;
        string sname;
        string scollege;
        public Student(int sid, string name, string scollege) : base(111, "BBB", "ameerpet")
          {
            this.sid=sid;
            this.sname=sname;
            this.scollege=scollege;
          }
    public void studentdisplay()
        {
            Console.WriteLine("Student id is" + sid);
            Console.WriteLine("Student name is" + sname);
            Console.WriteLine("Student college is" + scollege);
            base.branchdisplay();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
        Student obj = new Student(1, "john", "IIIT");
        obj.studentdisplay();
        }
    }
}
