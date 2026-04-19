def kalkulator():
    print("Zadanie 1 - Kalkulator")
    liczba1 = float(input("Podaj pierwszą liczbę: "))
    liczba2 = float(input("Podaj drugą liczbę: "))
    operacja = input("Podaj operację (+, -, *, /): ")

    if operacja == "+":
        wynik = liczba1 + liczba2
        print("Wynik:", wynik)
    elif operacja == "-":
        wynik = liczba1 - liczba2
        print("Wynik:", wynik)
    elif operacja == "*":
        wynik = liczba1 * liczba2
        print("Wynik:", wynik)
    elif operacja == "/":
        if liczba2 != 0:
            wynik = liczba1 / liczba2
            print("Wynik:", wynik)
        else:
            print("Nie można dzielić przez zero.")
    else:
        print("Niepoprawna operacja.")


def konwerter_temperatur():
    print("Zadanie 2 - Konwerter temperatur")
    wybor = input("Wpisz C jeśli chcesz zamienić Celsjusze na Fahrenheity lub F w drugą stronę: ")
    temperatura = float(input("Podaj temperaturę: "))

    if wybor == "C" or wybor == "c":
        fahrenheit = temperatura * 1.8 + 32
        print(f"{temperatura:.2f}°C = {fahrenheit:.2f}°F")
    elif wybor == "F" or wybor == "f":
        celsjusz = (temperatura - 32) / 1.8
        print(f"{temperatura:.2f}°F = {celsjusz:.2f}°C")
    else:
        print("Niepoprawny wybór.")


def srednia_ocen():
    print("Zadanie 3 - Średnia ocen ucznia")
    liczba_ocen = int(input("Ile ocen chcesz podać? "))

    suma = 0

    for i in range(liczba_ocen):
        while True:
            ocena = float(input(f"Podaj ocenę numer {i + 1}: "))

            if ocena < 1 or ocena > 6:
                print("Niewłaściwa ocena. Ocena musi być w skali od 1 do 6.")
            else:
                break

        suma = suma + ocena

    srednia = suma / liczba_ocen

    print(f"Średnia: {srednia:.2f}")

    if srednia >= 3.0:
        print("Uczeń zdał.")
    else:
        print("Uczeń nie zdał.")


def menu():
    while True:
        print()
        print("MENU")
        print("1 - Kalkulator")
        print("2 - Konwerter temperatur")
        print("3 - Średnia ocen")
        print("0 - Koniec")

        wybor = input("Wybierz zadanie: ")
        print()

        if wybor == "1":
            kalkulator()
        elif wybor == "2":
            konwerter_temperatur()
        elif wybor == "3":
            srednia_ocen()
        elif wybor == "0":
            print("Koniec programu.")
            break
        else:
            print("Nie ma takiej opcji.")


menu()
