using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace KontrolnayaBlin
{
    internal class Quest
    {
        private string questName;
        private string questStatus;
        private int questRevard;

        
        public string QuestName
        {
            get { return questName; }

        }

        public string QuestStatus
        {
            get { return questStatus; }
        }

        public int QuestRevard
        {
            get { return questRevard; }
        }

        
        public Quest(string questName, string questStatus, int questRevard)
        {
            this.questName = questName;
            this.questStatus = questStatus;
            this.questRevard = questRevard;
        }

        public override string ToString()
        {
            return $"{QuestName} | {QuestStatus} | {QuestRevard}";
        }
    }



}

