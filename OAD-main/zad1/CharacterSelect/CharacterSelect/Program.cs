using CharacterSelect.Application.Factory;
using CharacterSelect.Domain.Enum;

namespace CharacterSelect;

public static class Program
{
    public static void Main()
    {
        Console.Title = "Character Select";
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== WYBÓR POSTACI ===");
            Console.WriteLine("1) Wojownik");
            Console.WriteLine("2) Mag");
            Console.WriteLine("3) Łotrzyk");
            Console.WriteLine("4) Paladyn");
            Console.WriteLine("5) Łucznik");
            Console.WriteLine("6) Nekromanta");
            Console.WriteLine("0) Wyjście");
            Console.Write("Wybierz klasę [0-6]: ");

            string? input = Console.ReadLine();
            if (input == "0") break;

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > 6)
            {
                Pause("Niepoprawny wybór. Naciśnij Enter...");
                continue;
            }

            Console.Write("Podaj imię postaci (Enter = domyślne): ");
            string? name = Console.ReadLine();

            var character = CharacterFactory.Create((CharacterClass)choice, name);

            while (true)
            {
                Console.Clear();
                Console.WriteLine(">>> TWOJA POSTAĆ");
                character.Describe();

                Console.WriteLine("\n=== MENU AKCJI ===");
                Console.WriteLine("1. Atak");
                Console.WriteLine("2. Umiejętność specjalna");
                Console.WriteLine("3. Powrót do wyboru postaci");
                Console.Write("Wybierz akcję: ");

                string? action = Console.ReadLine();
                Console.WriteLine();

                switch (action)
                {
                    case "1":
                        character.Attack();
                        Pause("\nNaciśnij Enter, aby kontynuować...");
                        break;
                    case "2":
                        character.UseSpecial();
                        Pause("\nNaciśnij Enter, aby kontynuować...");
                        break;
                    case "3":
                        break;
                    default:
                        Pause("Niepoprawny wybór. Naciśnij Enter...");
                        continue;
                }

                if (action == "3") break;
            }
        }

        Console.WriteLine("\nDzięki za grę! Do zobaczenia!");
    }

    private static void Pause(string message)
    {
        Console.WriteLine(message);
        Console.ReadLine();
    }
}
