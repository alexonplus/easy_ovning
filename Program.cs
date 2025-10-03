namespace easy_ovning
{
    using System;


    class Program
    {
        static void Main(string[] args)
        {
            Person person1 = CreatePerson("person 1");
            Person person2 = CreatePerson("person 2");

            Console.WriteLine("\n--- Presentationer ---");
            person1.Introduce();
            person2.Introduce();
            Console.ReadLine();
        }

        static Person CreatePerson(string personLabel)
        {
            var person = new Person();
            Console.WriteLine($"Ange namn för {personLabel}:");
            person.Name = Console.ReadLine();

            Console.WriteLine($"Ange ålder för {personLabel}:");
            person.Age = int.Parse(Console.ReadLine());

            Console.WriteLine($"Ange favoritfärg för {personLabel}:");
            person.FavoriteColor = Console.ReadLine();

            Console.WriteLine();
            return person;
        }


    }
}





