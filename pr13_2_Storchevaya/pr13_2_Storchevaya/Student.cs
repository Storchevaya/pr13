using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13_2_Storchevaya
{
    class Student
    {
        private string name;
        private string surname;
        private string recordBookNumber;
        private int age;
        private string group;
        public Student(string name, string surname, string recordBookNumber, int age, string group)
        {
            this.name = name;
            this.surname = surname;
            this.recordBookNumber = recordBookNumber;
            this.age = age;
            this.group = group;
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public string Group
        {
            get { return group; }
            set { group = value; }
        }
        public string getName()
        {

            return this.name;
        }
        public string getSurname()
        {
            return this.surname;
        }
        public string getRecordBookNumber()
        {
            return this.recordBookNumber;
        }
        public void setName(string name)
        {
            this.name = name;
        }
        public void setSurname(string surname)
        {
            this.surname = surname;
        }
        public void setRecordBookNumber(string recordBookNumber)
        {
            this.recordBookNumber = recordBookNumber;
        }
        public string getGroup()
        {
            return group;
        }
        public int getAge()
        {
            return age;
        }
    }
}
