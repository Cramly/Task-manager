using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using System.Text.Json;

namespace Practice
{
    class TaskManager
    {
        private List<TaskItem> tasks;
        private int nextId = 1;

        private string FileName;


        public TaskManager(string FileName)
        {
            tasks = new List<TaskItem>();
            this.FileName = FileName;
            LoadFromFile(FileName);
        }

        public void AddTask(string title, string description)
        {
            int id = nextId;
            nextId++;
            TaskItem task = new TaskItem(id, title, description);
            tasks.Add(task);
            SaveToFile(FileName);
        }

        public void ShowTasks()
        {
            tasks.Sort((a, b) => a.IsCompleted.CompareTo(b.IsCompleted));
            foreach (TaskItem task in tasks)
            {
                task.Print();
            }
        }
        public void CompleteTask(int id)
        {
            TaskItem task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
                SaveToFile(FileName);
                System.Console.WriteLine($"Задача {id} отмечена как выполненная");
            }
            else
            {
                System.Console.WriteLine($"Задача с номером {id} не найдена");
            }

        }
        public void RemoveTask(int id)
        {
            TaskItem task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                SaveToFile(FileName);
                System.Console.WriteLine($"Задача {id} была удалена");
            }
            else
            {
                System.Console.WriteLine($"Задача с номером {id} не найдена");
            }
        }

        public void SaveToFile(string FileName)
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FileName, json);
        }
        public void LoadFromFile(string FileName)
        {
            if (File.Exists(FileName))
            {
                string json = File.ReadAllText(FileName);
                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
                if (tasks.Count > 0)
                    nextId = tasks.Max(t => t.Id) + 1;
            }
        }
    }
}
    
