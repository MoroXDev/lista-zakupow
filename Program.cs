List<string> Products = new List<string>();
Products.Add("kartofle");
Products.Add("mleko");
Products.Add("woda");
Products.Add("chleb");
Products.Add("ogórki");

Console.WriteLine("Produkty:");
PrintList(ref Products);

Console.WriteLine("Produkty (alfabetycznie):");
Products.Sort();
PrintList(ref Products);

Products.Remove("chleb");
Products.Remove("ogórki");
Products.Remove("woda");

Console.WriteLine("bez trzech produktów:");
PrintList(ref Products);

Console.WriteLine();

Console.WriteLine("Podaj miesiac, by otrzymać jego numer: ");
{
    bool isMonthValid = false;

    while (!isMonthValid)
    {
        string? month = Console.ReadLine();
        month = month?.ToLower();
        month = month?.Replace('ą', 'a')
       .Replace('ć', 'c')
       .Replace('ę', 'e')
       .Replace('ł', 'l')
       .Replace('ń', 'n')
       .Replace('ó', 'o')
       .Replace('ś', 's')
       .Replace('ź', 'z')
       .Replace('ż', 'z');

        if (Enum.TryParse<Month>(month, true, out Month result))
        {
            isMonthValid = true;
            Console.WriteLine("Numer miesiąca to: " + ((int)result + 1));
        }
        else
            Console.WriteLine("Niepoprawna nazwa miesiąca, wpisz ponownie: ");
    }
}

Dictionary<string, string> pl_en_dic = new Dictionary<string, string>()
{
    { "styczen", "january" },
    {"luty", "february"},
    {"marzec", "march"},
    {"kwiecien", "april"},
    {"maj", "may" },
    {"czerwiec", "june" },
    {"lipiec", "july" },
    {"sierpien", "august" },
    {"wrzesien", "september" },
    {"pazdziernik", "october" },
    {"listopad", "november" },
    {"grudzien", "december" }
};

Console.WriteLine("Podaj miesiac, by otrzymać angielskie tłumaczenie: ");
{
    bool isMonthValid = false;
    while (!isMonthValid)
    {
        string? month = Console.ReadLine();
        month = month?.ToLower();
        month = month?.Replace('ą', 'a')
        .Replace('ć', 'c')
        .Replace('ę', 'e')
        .Replace('ł', 'l')
        .Replace('ń', 'n')
        .Replace('ó', 'o')
        .Replace('ś', 's')
        .Replace('ź', 'z')
        .Replace('ż', 'z');

        if (month != null && pl_en_dic.TryGetValue(month, out string? value))
        {
            isMonthValid = true;
            Console.WriteLine("angielskie tłumaczenie to: " + value);
        }
        else
            Console.WriteLine("Podany miesiąc jest niepoprawny, wpisz ponownie: ");
    }
}

static void PrintList(ref List<string> Produkty)
{
    foreach (string produkt in Produkty)
    {
        Console.WriteLine(produkt);
    }
}
enum Month
{
    STYCZEN,
    LUTY,
    MARZEC,
    KWIECIEN,
    MAJ,
    CZERWIEC,
    LIPIEC,
    SIERPIEN,
    WRZESIEN,
    PAZDZIERNIK,
    LISTOPAD,
    GRUDZIEN
};
