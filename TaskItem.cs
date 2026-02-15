using System;
using System.Data.Common;
using System.Runtime.ConstrainedExecution;
namespace Practice
{
    class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }

        public TaskItem(int Id, string Title, string Description)
        {
            this.Id = Id;
            this.Title = Title;
            this.Description = Description;
            this.IsCompleted = false;
        }
        
        public void Print()
        {
            if (IsCompleted)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                System.Console.WriteLine($"{Id}. {Title} - {Description} -- Done");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                System.Console.WriteLine($"{Id}. {Title} - {Description}");
            }
            Console.ResetColor();
        }
        
    }
}
