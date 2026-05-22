using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KontrolnayaBlin
{
    public delegate void QuestDelegat<T>(T item);
    internal class GenericStorage<T>
    {
        

        private List<T> itemsList = new List<T>();
        public event QuestDelegat<T> ItemLoaded;
        public event QuestDelegat<T> ItemSelected;

        public void Add(T item)
        {
            itemsList.Add(item);
            ItemLoaded?.Invoke(item); 
        }




        public IEnumerable<T> GetLazyFiltered(IFilter<T> filter)
        {
            foreach (var item in itemsList)
            {
                if (filter.IsMatch(item))
                {
                   
                    ItemSelected?.Invoke(item);
                    yield return item;
                }
            }
        }





    }

}
