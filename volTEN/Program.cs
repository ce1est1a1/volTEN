using volTEN.Structs;
using volTEN.Classes;

namespace Task_Homework
{
    class Program
    {

        static List<Student> students = new List<Student>();

        static string sourceFile = "Txt's//students.txt";
        static string eventsFile = "events.txt";

        static void Main(string[] args)
        {
            Console.WriteLine("--- Задача 1. Организация мероприятия ---");

            if (!LoadStudents(sourceFile))
            {
                Console.WriteLine("Ошибка: Файл " + sourceFile + " не найден!");

                return;
            }
            Console.WriteLine("Студенты успешно загружены: " + students.Count + " чел.");

            Console.Write("Введите название мероприятия: ");
            string eventName = Console.ReadLine();

            Console.Write("Введите дату мероприятия (например, 30.11.2025): ");
            string dateStr = Console.ReadLine();
            DateTime eventDate;

            if (!DateTime.TryParse(dateStr, out eventDate))
            {
                eventDate = DateTime.Now;
                Console.WriteLine("Некорректная дата. Будет использована сегодняшняя: " + eventDate.ToShortDateString());
            }

            Console.Write("Сколько человек нужно выбрать от каждой группы? ");
            string countInput = Console.ReadLine();
            int countPerGroup;

            // Если ввели не число, берем 1 по умолчанию
            if (!int.TryParse(countInput, out countPerGroup))
            {
                countPerGroup = 1;
            }

            // 3. Выбор участников
            RunEventSelection(eventName, eventDate, countPerGroup);


            Console.WriteLine("\n--- Задача 2. Реакция на событие (Хобби) ---");
            Person p1 = new Person("Антон", "Игры");
            Person p2 = new Person("Ксюша", "Рисование");
            Person p3 = new Person("Дима", "Игры"); 

            Console.Write("Введите событие (например: Игры, Танцы, Учеба): ");
            string interestEvent = Console.ReadLine();

            p1.ReactToEvent(interestEvent);
            p2.ReactToEvent(interestEvent);
            p3.ReactToEvent(interestEvent);

            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }

        // Метод загрузки студентов. Возвращает true, если успешно.
        static bool LoadStudents(string path)
        {
            if (!File.Exists(path))
            {
                return false;
            }

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                // Пропускаем пустые строки
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(';');

                // Проверяем, что строка правильного формата (Имя;Группа)
                if (parts.Length >= 2)
                {
                    Student s = new Student();
                    s.Name = parts[0].Trim(); 
                    s.Group = parts[1].Trim();
                    s.MissedEventsCount = 0;

                    students.Add(s);
                }
            }
            return true;
        }

        // Логика выбора участников и записи в файл
        static void RunEventSelection(string name, DateTime date, int countPerGroup)
        {
            // Список для "лотереи". Сюда складываем студентов.
            // Тех, кто пропускал, можно добавить несколько раз, чтоб повысить шанс
            List<Student> lotteryList = new List<Student>();

            foreach (Student s in students)
            {
                // Добавляем студента в барабан один раз
                lotteryList.Add(s);
                
                for (int i = 0; i < s.MissedEventsCount; i++)
                {
                    lotteryList.Add(s);
                }
            }

            Random rnd = new Random();
            List<Student> selectedStudents = new List<Student>();

            // Считаем, сколько всего нам нужно людей (примерно)
            // Это упрощенная логика: просто набираем нужное кол-во случайных людей
            int totalNeed = countPerGroup * 2;

            // Крутим барабан, пока не наберем людей или пока не кончатся кандидаты
            while (selectedStudents.Count < totalNeed && lotteryList.Count > 0)
            {
                int index = rnd.Next(lotteryList.Count);
                Student luckyStudent = lotteryList[index];

                // Проверяем, не выбрали ли мы его уже 
                bool alreadySelected = false;
                foreach (Student existing in selectedStudents)
                {
                    if (existing.Name == luckyStudent.Name)
                    {
                        alreadySelected = true;
                        break;
                    }
                }

                if (!alreadySelected)
                {
                    selectedStudents.Add(luckyStudent);
                }

                // Убираем этот "билетик" из барабана
                lotteryList.RemoveAt(index);
            }

            // Записываем результат в файл events.txt
            using (StreamWriter writer = new StreamWriter(eventsFile, true))
            {
                writer.WriteLine("Дата: " + date.ToShortDateString() + " | Событие: " + name);
                writer.WriteLine("Отобранные участники:");
                foreach (Student s in selectedStudents)
                {
                    writer.WriteLine("- " + s.Name + " (" + s.Group + ")");
                }
                writer.WriteLine("------------------------------------------------");
            }

            Console.WriteLine("Результат записан в файл " + eventsFile);
        }
    }
}

