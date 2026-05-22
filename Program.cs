using KontrolnayaBlin;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;

namespace Kontrolnaya
{


    internal class Program
    {
        public delegate void QuestDelegat(Quest quest);


        static async Task Main(string[] args)
        {
            string quests = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "quests.txt");

            if (!File.Exists(quests))
            {
                string[] defaultContent = new[]
                {
                "Find Sword;Active;100",
                "Defeat Boss;Locked;500",
                "Talk to NPC;Completed;50",
                "Collect Herbs;Active;30",
                "Open Gate;Locked;200",
                "Save Village;Active;300",
                "Find Secret Room;Completed;150",
                "Kill Dragon;Locked;1000"
                };
                await File.WriteAllLinesAsync(quests, defaultContent);
            }

            var storage = new GenericStorage<Quest>();





            storage.ItemLoaded += q => Console.WriteLine($"Загружен квест: {q}");
            storage.ItemSelected += q => Console.WriteLine($"Выбран квест: {q}");

            Console.WriteLine("Загрузка квестов из файла quests.txt...");
            await LoadQuestsAsync(quests, storage);

            Console.WriteLine("Создана ленивая выборка активных квестов.");
            var activeSelection = storage.GetLazyFiltered(new ActiveFilter());
            Console.WriteLine("До перебора квесты ещё не выбраны.\n");

            Console.WriteLine("Начинаем перебор активных квестов:");
            foreach (var quest in activeSelection)
            {
                Console.WriteLine($"Активный квест: {quest}");
            }
            Console.WriteLine();

            Console.WriteLine("Дорогие квесты:");
            var expensiveSelection = storage.GetLazyFiltered(new ExpensiveFilter());
            foreach (var quest in expensiveSelection)
            {
                Console.WriteLine($"Дорогой квест: {quest}");
            }
        }






        public static async Task LoadQuestsAsync(string quests, GenericStorage<Quest> storage)
        {

            string[] lines = await File.ReadAllLinesAsync(quests);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

               
                string[] parts = line.Split(';');

                if (parts.Length == 3)
                {
                    string name = parts[0].Trim();
                    string status = parts[1].Trim();




                    if (int.TryParse(parts[2].Trim(), out int reward))
                    {
                        
                        Quest quest = new Quest(name, status, reward);
                        storage.Add(quest);
                    }
                }
            }

        }
    }
}
