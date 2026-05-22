using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KontrolnayaBlin
{
    internal interface IFilter<T>
    {
        bool IsMatch(T item);
    }

    internal class ActiveFilter : IFilter<Quest>
    {
        public bool IsMatch(Quest item) => item.QuestStatus == "Active";

    }

    internal class ExpensiveFilter : IFilter<Quest>
    {
        public bool IsMatch(Quest item) => item.QuestRevard > 200;
    }

}

