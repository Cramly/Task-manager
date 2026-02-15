using System;
using System.Drawing;
namespace Practice
{
    class Program
    {
        static void Main()
        {
            string FileName = "tasks.json";
            TaskManager manager = new TaskManager(FileName);

            while (true)
            {
                System.Console.WriteLine("1. Добавить задачу");
                System.Console.WriteLine("2. Показать задачи");
                System.Console.WriteLine("3. Выполнить задачу");
                System.Console.WriteLine("4. Удалить задачу");
                System.Console.WriteLine("0. Выход");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    System.Console.WriteLine("Введите название задачи: ");
                    string title = Console.ReadLine();
                    System.Console.WriteLine("Введите описание задачи: ");
                    string description = Console.ReadLine();

                    manager.AddTask(title, description);
                }
                else if (choice == "2")
                {
                    manager.ShowTasks();
                }
                else if (choice == "3") 
                {
                    System.Console.WriteLine("Введите номер задачи: ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out int id))
                    {
                        manager.CompleteTask(id);
                    }
                    else
                    {
                        System.Console.WriteLine("Некорректный номер");
                    }

                }
                else if (choice == "4")
                {
                    System.Console.WriteLine("Введите номер задачи: ");
                    string input = Console.ReadLine();
                    if (int.TryParse(input, out int id))
                    {
                        manager.RemoveTask(id);
                    }
                    else
                    {
                        System.Console.WriteLine("Некорректный номер");
                    }
                }
                else if(choice == "0")
                {
                    System.Console.WriteLine("Выход из проограммы");
                    break;
                }
                
            }

        }
    }
}