using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    internal class ExperienceSystem
    {
        private int currentExp;
        private int currentLevel=1;
        public int level { get { return currentLevel; } }
        private int expToNextLevel;
        public ExperienceSystem()
        {

        }
        public void eNextLevel()
        {
            expToNextLevel = 100 * level * level;
            
        }
        public void AddExperience(int exp)
        {
            eNextLevel();
            if (exp > 0)
            {
                if(expToNextLevel>exp + currentExp)
                {
                    currentExp += exp;
                }
                if(expToNextLevel<exp + currentExp)
                {
                    while(exp+currentExp > expToNextLevel)
                    {
                        currentLevel++;
                        exp = exp - (expToNextLevel - currentExp);
                        eNextLevel();
                    }
                    expToNextLevel += exp;

                }
            }
            else
            {
                Console.WriteLine("Опыт не может быть отрицательным");
            }
            
        }
        public string GetProgress()
        {
            eNextLevel();
            return $"Уровень {level}: {currentExp}/{expToNextLevel}";
        }
    }
}
