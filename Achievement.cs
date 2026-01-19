using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    internal class Achievement
    {
        private int Id;
        public int id { get { return Id; } } 
        private string Name;
        public string name { get { return Name; } }
        private string Description;
        private bool IsUnlocked;
        public bool isUnlocked { get {return IsUnlocked; } set { IsUnlocked = value; } }
        public Achievement(int Id, string Name, string Description)
        {
            this.Id = Id;
            this.Name = Name;
            this.Description = Description;
            
        }
    }
}
