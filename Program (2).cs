using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TrpoLab
{
    /// <summary>Вспомогательные методы консольного ввода с проверкой корректности данных.</summary>
    static class ConsoleInput
    {
        public static string ReadString(string prompt)
        {
            string value;
            do
            {
                Console.Write(prompt);
                value = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (string.IsNullOrWhiteSpace(value));
            return value.Trim();
        }

        public static int ReadInt(string prompt, int min, int max)
        {
            int result = 0;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                correctInput = int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max;
                if (!correctInput)
                {
                    Console.WriteLine($"Ошибка ввода! Введите целое число от {min} до {max}.");
                }
            }
            while (!correctInput);
            return result;
        }

        public static double ReadPositiveDouble(string prompt)
        {
            double result = 0;
            bool correctInput = false;
            do
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Replace('.', ',');
                correctInput = double.TryParse(text, out result) && result > 0;
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода! Введите положительное число.");
                }
            }
            while (!correctInput);
            return result;
        }

        public static void Pause()
        {
            Console.Write("\r\nНажмите \"Ввод\" для продолжения");
            Console.ReadLine();
        }
    }

    class Program
    {
        // Данные системы
        static List<Developer> developers = new List<Developer>();
        static List<TechnicalTask> tasks = new List<TechnicalTask>();
        static List<Project> projects = new List<Project>();
        static Manager manager = new Manager("Кузнецов", "Алексей");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            SeedDevelopers();

            byte selectItem = 0;
            while (selectItem != 8)
            {
                Console.Clear();
                Console.WriteLine("Система \"Команда разработчиков\"\r\n");
                Console.WriteLine("Выберите действие для совершения операции:");
                Console.WriteLine("1 - Создать техническое задание (Заказчик)");
                Console.WriteLine("2 - Показать технические задания");
                Console.WriteLine("3 - Оформить проект по ТЗ (Менеджер)");
                Console.WriteLine("4 - Отметить затраченные часы (Разработчик)");
                Console.WriteLine("5 - Показать проекты и счета");
                Console.WriteLine("6 - Завершить проект");
                Console.WriteLine("7 - Показать разработчиков");
                Console.WriteLine("8 - Выход");

                selectItem = (byte)ConsoleInput.ReadInt("> ", 1, 8);
                Console.WriteLine();

                switch (selectItem)
                {
                    case 1:
                        CreateTechnicalTask();
                        break;
                    case 2:
                        ShowTasks();
                        break;
                    case 3:
                        CreateProject();
                        break;
                    case 4:
                        LogHours();
                        break;
                    case 5:
                        ShowProjects();
                        break;
                    case 6:
                        FinishProject();
                        break;
                    case 7:
                        ShowDevelopers();
                        break;
                    case 8:
                        Console.WriteLine("Работа программы завершена.");
                        continue;
                }
                ConsoleInput.Pause();
            }
        }

        static void SeedDevelopers()
        {
            developers.Add(new Developer("Иванов", "Иван", Qualification.Junior, 15m));
            developers.Add(new Developer("Петров", "Петр", Qualification.Junior, 15m));
            developers.Add(new Developer("Сидоров", "Сергей", Qualification.Middle, 25m));
            developers.Add(new Developer("Козлов", "Андрей", Qualification.Middle, 26m));
            developers.Add(new Developer("Орлов", "Максим", Qualification.Middle, 27m));
            developers.Add(new Developer("Смирнов", "Олег", Qualification.Senior, 40m));
            developers.Add(new Developer("Новиков", "Дмитрий", Qualification.Senior, 45m));
        }

        // 1. Заказчик создает ТЗ
        static void CreateTechnicalTask()
        {
            Console.WriteLine("--- Создание технического задания ---");
            string lastName = ConsoleInput.ReadString("Фамилия заказчика: ");
            string firstName = ConsoleInput.ReadString("Имя заказчика: ");
            string company = ConsoleInput.ReadString("Организация: ");
            string title = ConsoleInput.ReadString("Название проекта: ");

            TechnicalTask task = new TechnicalTask(title, new Customer(lastName, firstName, company));

            int addMore = 1;
            while (addMore == 1)
            {
                Console.WriteLine("\r\nНовая работа:");
                string name = ConsoleInput.ReadString("Название работы: ");
                Console.WriteLine("Квалификация: 1 - Junior, 2 - Middle, 3 - Senior");
                Qualification q = (Qualification)ConsoleInput.ReadInt("> ", 1, 3);
                int count = ConsoleInput.ReadInt("Количество специалистов (1-10): ", 1, 10);
                double hours = ConsoleInput.ReadPositiveDouble("Часов на одного специалиста: ");

                task.Add(new WorkItem(name, q, count, hours));

                addMore = ConsoleInput.ReadInt("Добавить еще работу? (1 - да, 0 - нет): ", 0, 1);
            }

            tasks.Add(task);
            Console.WriteLine($"\r\nТЗ №{task.Id} \"{task.Title}\" передано менеджеру.");
        }

        // 2. Просмотр ТЗ
        static void ShowTasks()
        {
            Console.WriteLine("--- Технические задания ---");
            if (tasks.Count == 0)
            {
                Console.WriteLine("Технических заданий нет.");
                return;
            }

            foreach (TechnicalTask t in tasks)
            {
                Console.WriteLine($"\r\nТЗ №{t.Id} \"{t.Title}\" [{(t.IsProcessed ? "проект оформлен" : "ожидает рассмотрения")}]");
                Console.WriteLine($"Заказчик: {t.Customer.FullName} ({t.Customer.Company})");
                int i = 1;
                foreach (WorkItem w in t.Works)
                {
                    Console.WriteLine($"  {i++}) {w}");
                }
            }
        }

        // 3. Менеджер оформляет проект
        static void CreateProject()
        {
            Console.WriteLine("--- Оформление проекта ---");
            List<TechnicalTask> pending = tasks.Where(t => !t.IsProcessed).ToList();
            if (pending.Count == 0)
            {
                Console.WriteLine("Нет технических заданий, ожидающих рассмотрения.");
                return;
            }

            foreach (TechnicalTask t in pending)
            {
                Console.WriteLine($"{t.Id} - \"{t.Title}\" ({t.Customer.FullName})");
            }

            int id = ConsoleInput.ReadInt("Введите номер ТЗ: ", 1, int.MaxValue);
            TechnicalTask task = pending.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                Console.WriteLine("ТЗ с таким номером среди ожидающих нет.");
                return;
            }

            string error;
            Project project = manager.CreateProject(task, developers, out error);
            if (project == null)
            {
                Console.WriteLine("\r\nПроект не оформлен. " + error);
                return;
            }

            projects.Add(project);
            Console.WriteLine($"\r\nПроект №{project.Id} оформлен менеджером {manager.LastName} {manager.FirstName}.");
            PrintProject(project);
        }

        // 4. Разработчик отмечает часы
        static void LogHours()
        {
            Console.WriteLine("--- Отметка затраченных часов ---");
            List<Project> active = projects.Where(p => !p.IsFinished).ToList();
            if (active.Count == 0)
            {
                Console.WriteLine("Нет активных проектов.");
                return;
            }

            foreach (Project p in active)
            {
                Console.WriteLine($"{p.Id} - \"{p.Task.Title}\"");
            }

            int projectId = ConsoleInput.ReadInt("Введите номер проекта: ", 1, int.MaxValue);
            Project project = active.FirstOrDefault(p => p.Id == projectId);
            if (project == null)
            {
                Console.WriteLine("Активного проекта с таким номером нет.");
                return;
            }

            Console.WriteLine("\r\nРазработчики проекта:");
            foreach (Assignment a in project.Assignments)
            {
                Console.WriteLine($"{a.Developer.Id} - {a.Developer.FullName} ({a.Work.Name}), отмечено {a.LoggedHours} ч.");
            }

            int devId = ConsoleInput.ReadInt("Введите номер разработчика: ", 1, int.MaxValue);
            Developer developer = project.Assignments
                .Select(a => a.Developer)
                .FirstOrDefault(d => d.Id == devId);
            if (developer == null)
            {
                Console.WriteLine("Такой разработчик в проекте не участвует.");
                return;
            }

            double hours = ConsoleInput.ReadPositiveDouble("Количество часов: ");
            if (project.LogHours(developer, hours))
            {
                Console.WriteLine($"Отмечено {hours} ч. для {developer.FullName}.");
            }
            else
            {
                Console.WriteLine("Не удалось отметить часы.");
            }
        }

        // 5. Просмотр проектов
        static void ShowProjects()
        {
            Console.WriteLine("--- Проекты и счета ---");
            if (projects.Count == 0)
            {
                Console.WriteLine("Проектов нет.");
                return;
            }

            foreach (Project p in projects)
            {
                PrintProject(p);
            }
        }

        static void PrintProject(Project p)
        {
            Console.WriteLine($"\r\nПроект №{p.Id} \"{p.Task.Title}\" [{(p.IsFinished ? "завершен" : "в работе")}]");
            Console.WriteLine($"Заказчик: {p.Task.Customer.FullName} ({p.Task.Customer.Company})");
            foreach (Assignment a in p.Assignments)
            {
                Console.WriteLine($"  {a.Work.Name}: {a.Developer.FullName} ({a.Developer.Qualification}), " +
                                  $"план {a.Work.Hours} ч., отмечено {a.LoggedHours} ч.");
            }
            Console.WriteLine($"Стоимость проекта: {p.CalculateCost():F2} руб.");
            if (p.Invoice != null)
            {
                Console.WriteLine($"Счет №{p.Invoice.Number} от {p.Invoice.Date:dd.MM.yyyy} " +
                                  $"выставлен {p.Invoice.Customer.FullName} на сумму {p.Invoice.Amount:F2} руб.");
            }
        }

        // 6. Завершение проекта
        static void FinishProject()
        {
            Console.WriteLine("--- Завершение проекта ---");
            List<Project> active = projects.Where(p => !p.IsFinished).ToList();
            if (active.Count == 0)
            {
                Console.WriteLine("Нет активных проектов.");
                return;
            }

            foreach (Project p in active)
            {
                Console.WriteLine($"{p.Id} - \"{p.Task.Title}\"");
            }

            int id = ConsoleInput.ReadInt("Введите номер проекта: ", 1, int.MaxValue);
            Project project = active.FirstOrDefault(p => p.Id == id);
            if (project == null)
            {
                Console.WriteLine("Активного проекта с таким номером нет.");
                return;
            }

            project.Finish();
            Console.WriteLine("Проект завершен, разработчики освобождены.");
        }

        // 7. Список разработчиков
        static void ShowDevelopers()
        {
            Console.WriteLine("--- Разработчики ---");
            foreach (Developer d in developers)
            {
                Console.WriteLine($"{d}, всего часов: {d.HoursWorked}");
            }
        }
    }
}
