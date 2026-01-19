using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExperienceSystem exp=new ExperienceSystem();
            exp.AddExperience(30);
            Console.WriteLine(exp.GetProgress());
            exp.AddExperience(2000);
            Console.WriteLine(exp.GetProgress());
            AchievementSystem system = new AchievementSystem();
            
            system.AddAchievement(new Achievement (1, "Первые шаги", "Начните игру" ));
            system.AddAchievement(new Achievement ( 2, "Коллекционер","Соберите 10 предметов" ));

            system.UnlockAchievement(1);
            Console.WriteLine(system.GetProgress());

        }
    }
}
