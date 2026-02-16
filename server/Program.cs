using System;

class Program{
    static void Main(){
        Console.WriteLine("Хай!");
        Console.WriteLine("Катаржин Григорий Михайлович");

        Console.WriteLine("Группа: ИСП-232");
        Console.WriteLine($"Текущая дата и время: {DateTime.Now}");
        
        while (true)
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1 — Показать ФИО");
            Console.WriteLine("2 — Показать группу");
            Console.WriteLine("3 — Показать дату");
            Console.WriteLine("4 — Выход");
            Console.Write("Выберите пункт: ");

            string? choice = Console.ReadLine();

            if (choice == "4")
            {
                break;
            }
        }
    }
}