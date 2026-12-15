using System.Text;

namespace Uppg20261211;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        // just manually call whatever thing you want here
    }

    static void One()
    {
        Console.WriteLine("Skriv in en lista namn, ett namn per rad. tom rad för att avsluta");
        var names = new List<string>();

        while (true)
        {
            var name = Console.ReadLine();
            if (name == "") break;
            names.Add(name);
        }

        Console.WriteLine("Namnen i bokstavsordninig:");
        foreach (var name in names.Order())
        {
            Console.WriteLine(name);
        }
    }

    // detta är uppgift 2
    public static int Max(List<int> Input) => Input.Max();

    static void Three()
    {
        var landAreas = new Dictionary<string, int> {
            { "sverige", 450 },
            { "norge", 385 },
            { "danmark", 43 },
            { "finland", 338 }
        };

        Console.WriteLine("vilket land vill du veta arean i 10^5 km^2 av?");
        string choice = Console.ReadLine();
        Console.WriteLine(landAreas[choice]);
    }

    // detta är uppgift 4
    public static bool FinnsTecknetIAllaSträngar(string[] Haystack, char Needle) => Haystack.All(x => x.Contains(Needle));

    static void Five()
    {
        Console.WriteLine("Mata in dina senaste månadslöner. en lön per rad. mata in 0 för att avsluta");

        List<int> salaries = [ .. Enumerable.InfiniteSequence(0, 0).Select(_ => int.Parse(Console.ReadLine()!)).TakeWhile(x => x != 0) ];

        Console.WriteLine($"Medel: {salaries.Average()}");

        bool evenSalaryCount = salaries.Count % 2 == 0;
        int centre = salaries.Count / 2;
        double median = evenSalaryCount ? (salaries[centre] + salaries[centre - 1]) / 2.0 : salaries[centre];

        Console.WriteLine($"Median: {median}");
    }

    static void Six()
    {
        Console.WriteLine("Skriv in namn på matvaror");
        string[] items = [.. Console.ReadLine()!.Split(' ')];

        Console.WriteLine("Skriv in matvarornas pricer");
        int[] prices = [.. Console.ReadLine()!.Split(' ').Select(int.Parse)];

        Dictionary<string, int> store = items.Zip(prices).ToDictionary();

        Console.WriteLine("Skriv in din handlingslista");
        string[] shoppingList = [.. Console.ReadLine()!.Split(' ')];

        int totalPrice = shoppingList.Sum(store.GetValueOrDefault);
        Console.WriteLine($"Priset för handlingslistan är {totalPrice}");
    }


    // detta är uppgift 7
    public static string[] FinnsIBåda(string[] First, string[] Second) => [.. First.Where(Second.Contains).CountBy(x => x).Select(x => x.Key)];

    static void Eight()
    {
        Console.WriteLine("Hur många koder vill du skriva in?");
        int count = int.Parse(Console.ReadLine()!);

        var dict = Enumerable.Repeat(0, count).Select(_ => Console.ReadLine()!.Split(' ', 2)).Select(x => (x[0][0], x[1][0])).ToDictionary();

        Console.WriteLine("Skriv in ditt hemliga meddelande");
        string input = Console.ReadLine()!;

        Console.WriteLine("Här är ditt avkodade meddelande:");
        char replaceRec(char v) => dict.TryGetValue(v, out char o) ? replaceRec(o) : v;
        Console.WriteLine(new string([.. input.Select(replaceRec)]));
    }
}