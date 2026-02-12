using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
namespace PraktikalExam
{
    public class Person
    {
        public string Name { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EGN { get; set; }
        public string Position { get; set; }
        public string WorkStatus { get; set; }

        public Person(string name, string middleName, string lastName, string egn, string position, string workStatus)
        {
            Name = name;
            MiddleName = middleName;
            LastName = lastName;
            EGN = egn;
            Position = position;
            WorkStatus = workStatus;
        }

        public override string ToString()
    {
        return $"Име: {Name}\n" +
               $"Презиме: {MiddleName}\n" +
               $"Фамилия: {LastName}\n" +
               $"ЕГН: {EGN}\n" +
               $"Длъжност: {Position}\n" +
               $"Работен статус: {WorkStatus}\n\n";
    }
    }
}
