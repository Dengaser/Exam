using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    internal class AchievementSystem
    {
        private List<Achievement> achi;
        public AchievementSystem()
        {
            achi = new List<Achievement>();
        }
        public void AddAchievement(Achievement achievement)
        {
            achi.Add(achievement);
        }
        public bool UnlockAchievement(int achievementId)
        {
            foreach (var achievement in achi)
            {
                if (achievement.id == achievementId)
                {
                    achievement.isUnlocked = true;
                    return true;
                }
                
                    

            }
            return false;
        }
        public string GetAchievement(int achievementId)
        {
            foreach (var achievement in achi)
            {
                if (achievement.id == achievementId)
                {
                    UnlockAchievement(achievementId);
                    return $"Вы получили достижение {achievement.name}";
                }



            }
            return null;

        }
        public int GetUnlockedCount()
        {
            int count = 0;
            foreach (var achievement in achi)
            {
                if( achievement.isUnlocked)
                    count++;

            }
            return count;
        }
        public void GetAllUnlocked()
        {
            foreach (var achievement in achi)
            {
                if (achievement.isUnlocked)
                {
                    Console.WriteLine(achievement.name);
                }
                    

            }
        }
        public string GetProgress()
        {
            return $"Достижения:{GetUnlockedCount()}/{achi.Count}";
        }



    }
}
