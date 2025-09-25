using konzol2mertmiertne;
using System.ComponentModel;
using System.Drawing;

namespace konzol2mertmiertne
{
    public class Program
    {
        static ServerConnection server = new ServerConnection("http://localhost:3000");
        static void Main(string[] args)
        {
            //egy ciklus ami folyton meghívja a menüt
            while (true)
            {
                //menü futtatása
                MenuHandler();
            }
        }
        //egy függvény ami kezeli a menüt
        static void MenuHandler()
        {
            //betölti az adatokat a szerverről
            LoadSubjcets();
            //ki kell írni egy menüt
            PrintMenu();
            //be kell kérni egy számot
            int num = ValidateNumber(1, 6);
            //Console.WriteLine("Sikeres szám megadás: " + num);
            //Kiválasztja a megfelelő függvényt
            SwitchMenu(num);
            Console.ReadKey();
        }

        //egy függvény ami kiírja a menüt
        static void PrintMenu()
        {
            Console.Clear();
            Console.WriteLine("[1] - Adatok listázása\n");
            Console.WriteLine("[2] - Adatok létrehozása\n");
            Console.WriteLine("[3] - Legnagyobb adat\n");
            Console.WriteLine("[4] - Legkisebb adat\n");
            Console.WriteLine("[5] - Adat törlése\n");
            Console.WriteLine("[6] - Kilépés\n");
        }

        //egy függvény ami megnézi helyes-e a beírt szám
        static int ValidateNumber(int min = int.MinValue, int max = int.MaxValue)
        {
            Console.WriteLine("Kérem adjon meg egy számot: ");
            string line = Console.ReadLine().Trim(' ', ',', '.');
            int result = 0;
            if (int.TryParse(line, out result))
            {
                if (result <= max && result >= min)
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("A szám nem a megadott határértéken belül van!");
                }
            }
            else
            {
                Console.WriteLine("Nem szám lett megadva!");
            }

            result = ValidateNumber(min, max);
            return result;
        }

        //egy függvény ami megnézi melyik számot írtuk be
        static void SwitchMenu(int num)
        {
            switch (num)
            {
                case 1:
                    Function1();
                    break;
                case 2:
                    Function2();
                    break;
                case 3:
                    Function3();
                    break;
                case 4:
                    Function4();
                    break;
                case 5:
                    Function5();
                    break;
                case 6:
                    Function6();
                    break;
                default:
                    Console.WriteLine("Hibás menüpont került megadásra!");
                    break;
            }
        }

        static async void LoadSubjcets()
        {
            server.subjects = await server.GetSubjects();
        }

        //egy függvény az első funkcióra
        static async void Function1()
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            foreach (Subject item in server.subjects)
            {
                Console.Write($"ID: {item.id} - {item.name} | ");
            }
            Console.ResetColor();
        }

        //egy függvény az második funkcióra
        static void Function2()
        {
            Console.WriteLine("Adj meg a tantárgyat amit hozzá akarsz adni: ");
            Console.ForegroundColor = ConsoleColor.Green;
            string answer = Console.ReadLine().Trim(' ', ',', '.');
            server.PostSubject(answer);
            Console.WriteLine("Sikeres hozzáadás!");
            Console.ResetColor();
        }

        //egy függvény a harmadik funkcióra
        static void Function3()
        {
            string longest = "";
            foreach (Subject item in server.subjects)
            {
                if (item.name.Length > longest.Length)
                {
                    longest = item.name;
                }
            }
            Console.WriteLine("A leghosszabb tantárgy név: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(longest);
            Console.ResetColor();
        }

        //egy függvény a negyedik funkcióra //
        static void Function4()
        {
            string shortest = server.subjects[0].name;
            foreach (Subject item in server.subjects)
            {
                if (item.name.Length < shortest.Length)
                {
                    shortest = item.name;
                }
            }
            Console.WriteLine("A legrövidebb tantárgy név: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(shortest);
            Console.ResetColor();
        }

        //egy függvény az ötödik funkcióra
        static void Function5()
        {
            //Auth()-t ki kell szedni
            Console.WriteLine("Add meg a törölni kívánt tantárgy ID-jét: ");
            Console.ForegroundColor = ConsoleColor.Red;
            int id = int.Parse(Console.ReadLine().Trim(' ', ',', '.'));
            server.deleteSubject(id);
            Console.ResetColor();
            Console.WriteLine("Sikeres törlés!");
        }

        //egy függvény a hatodik funkcióra
        static void Function6()
        {
            Console.WriteLine("Kilépés...");
            Thread.Sleep(1000);
            Environment.Exit(0);
        }
    }
}