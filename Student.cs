using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1._4_ASD
{
    public class Student
    {
        public string LastName;
        public string Name;
        public int Group;
        public int Student_ID;
        public Student(string LastName, string Name, int Group, int Student_ID) 
        {
            this.LastName = LastName;
            this.Name = Name;   
            this.Group = Group;
            this.Student_ID = Student_ID;
        }

    }

    
}
