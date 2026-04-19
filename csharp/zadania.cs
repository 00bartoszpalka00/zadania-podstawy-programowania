using System;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("MENU");
    Console.WriteLine("1 - Kalkulator");
    Console.WriteLine("2 - Konwerter temperatur");
    Console.WriteLine("3 - Srednia ocen");
    Console.WriteLine("0 - Koniec");
    Console.Write("Wybierz zadanie: ");

    string? wybor = Console.ReadLine();
    Console.WriteLine();

    switch (wybor)
    {
        case "1":
            Kalkulator();
            break;
        case "2":
            KonwerterTemperatur();
            break;
        case "3":
            SredniaOcen();
            break;
        case "0":
            Console.WriteLine("Koniec programu.");
            return;
        default:
            Console.WriteLine("Nie ma takiej opcji.");
            break;
    }
}

static void Kalkulator()
{
    Console.WriteLine("Zadanie 1 - Kalkulator");
    Console.Write("Podaj pierwszą liczbę: ");
    double liczba1 = double.Parse(Console.ReadLine() ?? "0");

    Console.Write("Podaj drugą liczbę: ");
    double liczba2 = double.Parse(Console.ReadLine() ?? "0");

    Console.Write("Podaj operację (+, -, *, /): ");
    string? operacja = Console.ReadLine();

    if (operacja == "+")
    {
        Console.WriteLine("Wynik: " + (liczba1 + liczba2));
    }
    else if (operacja == "-")
    {
        Console.WriteLine("Wynik: " + (liczba1 - liczba2));
    }
    else if (operacja == "*")
    {
        Console.WriteLine("Wynik: " + (liczba1 * liczba2));
    }
    else if (operacja == "/")
    {
        if (liczba2 != 0)
        {
            Console.WriteLine("Wynik: " + (liczba1 / liczba2));
        }
        else
        {
            Console.WriteLine("Nie można dzielić przez zero.");
        }
    }
    else
    {
        Console.WriteLine("Niepoprawna operacja.");
    }
}

static void KonwerterTemperatur()
{
    Console.WriteLine("Zadanie 2 - Konwerter temperatur");
    Console.Write("Wpisz C jeśli chcesz zamienić Celsjusze na Fahrenheity lub F w drugą stronę: ");
    string? wybor = Console.ReadLine();

    Console.Write("Podaj temperaturę: ");
    double temperatura = double.Parse(Console.ReadLine() ?? "0");

    if (wybor == "C" || wybor == "c")
    {
        double fahrenheit = temperatura * 1.8 + 32;
        Console.WriteLine($"{temperatura:F2}°C = {fahrenheit:F2}°F");
    }
    else if (wybor == "F" || wybor == "f")
    {
        double celsjusz = (temperatura - 32) / 1.8;
        Console.WriteLine($"{temperatura:F2}°F = {celsjusz:F2}°C");
    }
    else
    {
        Console.WriteLine("Niepoprawny wybór.");
    }
}

static void SredniaOcen()
{
    Console.WriteLine("Zadanie 3 - Średnia ocen ucznia");
    Console.Write("Ile ocen chcesz podać? ");
    int liczbaOcen = int.Parse(Console.ReadLine() ?? "0");

    double suma = 0;

    for (int i = 0; i < liczbaOcen; i++)
    {
        double ocena;

        while (true)
        {
            Console.Write($"Podaj ocenę numer {i + 1}: ");
            ocena = double.Parse(Console.ReadLine() ?? "0");

            if (ocena < 1 || ocena > 6)
            {
                Console.WriteLine("Niewłaściwa ocena. Ocena musi być w skali od 1 do 6.");
            }
            else
            {
                break;
            }
        }

        suma = suma + ocena;
    }

    double srednia = suma / liczbaOcen;

    Console.WriteLine($"Średnia: {srednia:F2}");

    if (srednia >= 3.0)
    {
        Console.WriteLine("Uczeń zdał.");
    }
    else
    {
        Console.WriteLine("Uczeń nie zdał.");
    }
}
