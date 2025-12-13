using System.ComponentModel;
using System.Data;
using System.Linq.Expressions;

//2 - 10
int BinToDec(string bin_value)
{
    if (string.IsNullOrEmpty(bin_value)) return 0;
    int dec = 0;

    for (int i = 0; i < bin_value.Length; i++)
    {
        if (bin_value[i] == '0')
        {
            dec += (int)Math.Pow(2, bin_value.Length - 1 - i) * 0;
        }
        if (bin_value[i] == '1')
        {
            dec += (int)Math.Pow(2, bin_value.Length - 1 - i) * 1;
        }
        if (bin_value[i] != '1' && bin_value[i] != '0')
        {
            return 0;
        }
    }
    return dec;
}
//10 - 2
string DecToBin(int dec_value)
{
    if (dec_value == 0) return "0";
    string bin_value = "";
    while (dec_value > 0)
    {
        bin_value += dec_value % 2;
        dec_value /= 2;
    }
    string bin_output = "";
    for (int i = bin_value.Length - 1; i > -1; i--)
    {
        bin_output += bin_value[i];
    }
    return bin_output;
}
//10 - 16
string DecToHex(int dec_value)
{
    if (dec_value == 0) return "0";
    string hex_value = "";
    char[] hex_chars = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
    while (dec_value > 0)
    {
        int remainder = dec_value % 16;
        hex_value = hex_chars[remainder] + hex_value;
        dec_value /= 16;
    }
    return hex_value;
}
//16 - 10
string HexToDec(string hex_value)
{
    if (string.IsNullOrEmpty(hex_value)) return "Invalid input";
    int dec = 0;
    char[] hex_chars = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };
    string upper = hex_value.ToUpper();
    if (upper.Any(c => !hex_chars.Contains(c)))
    {
        Console.WriteLine("Nie podałeś liczby szesnastkowej. Podaj liczbę szesnastkową.");
        return "Invalid hex digit in input";
    }
    else
    {
        for (int i = 0; i < upper.Length; i++)
        {
            int hex_digit = Array.IndexOf(hex_chars, upper[i]);
            if (hex_digit == -1)
            {
                return "Invalid hex digit: " + upper[i];
            }
            dec += hex_digit * (int)Math.Pow(16, upper.Length - 1 - i);
        }
        return dec.ToString();
    }
        
}
//10 - 8
int DecToOct(int dec_value)
{
        int oct_value = 0;
        int place = 1;
        while (dec_value > 0)
        {
            oct_value += (dec_value % 8) * place;
            dec_value /= 8;
            place *= 10;
        }
        return oct_value;
}
//8 - 10

int OctToDec(int oct_value)
{
    char[] oct_chars = { '0', '1', '2', '3', '4', '5', '6', '7' };
    int dec_value = 0;
    int place = 1;
    if (oct_value.ToString().Any(c => !oct_chars.Contains(c)))
    {
        Console.WriteLine("Nie podałeś liczby ósemkowej. Podaj liczbę ósemkową.");
        return -1;
    }
    else
    {
        while (oct_value > 0)
        {
            dec_value += (oct_value % 10) * place;
            oct_value /= 10;
            place *= 8;
        }
        return dec_value;
    }
}
bool exit = false;
powrót:
Console.Clear();
while (!exit)
{
    Console.WriteLine("Witaj użytkowniku, Wybierz opcję zamieniania liczb");
    Console.WriteLine("1. 2 - 10");
    Console.WriteLine("2. 10 - 2");
    Console.WriteLine("3. 10 - 16");
    Console.WriteLine("4. 16 - 10");
    Console.WriteLine("5. 10 - 8");
    Console.WriteLine("6. 8 - 10");
    Console.WriteLine("0. Wyłącz program");


    int wybór = 0;

    if (!int.TryParse(Console.ReadLine(), out wybór) || wybór > 6 || wybór < 0)
    {
        Console.WriteLine("Nie wpisałeś liczby, Podaj poprawną liczbę");
        Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
        Console.ReadKey();
        goto powrót;
    }
    else
    {
        switch (wybór)

        {
            case 1:
                Console.Clear();
                {
                    Console.WriteLine("Wybrałeś 2 - 10");
                    Console.WriteLine("Wpisz liczbę binarną");
                    
                    string inputBin = Console.ReadLine();
                    if (!int.TryParse(inputBin, out int LiczbaBinarna))
                    {
                        Console.WriteLine("Nie wpisałeś liczby binarnej, podaj liczbę binarną");
                        Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                        Console.ReadKey();
                        goto case 1;
                    }
                    else
                    {
                        string CiągBinarny = Convert.ToString(LiczbaBinarna);
                        bool isBinary = true;
                        for (int i = 0; i < CiągBinarny.Length; i++)
                        {
                            if (CiągBinarny[i] != '1' && CiągBinarny[i] != '0')
                            {
                                isBinary = false;
                                break;
                            }

                        }
                        if (isBinary)
                        {
                            int WynikDziesiętny = BinToDec(CiągBinarny);
                            Console.WriteLine($"Liczba binarna {CiągBinarny} w systemie dziesiętnym to: {WynikDziesiętny}");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("Nie wpisałeś liczby binarnej, wpisz liczbę binarną");
                            Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                            Console.ReadKey();
                            goto case 1;
                        }
                    }
                    Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                    Console.ReadKey();
                    goto powrót;
                }  
            case 2:
                {
                    Console.Clear();
                    Console.WriteLine("Wybrałeś 10 - 2");
                    Console.WriteLine("Wpisz liczbę dziesiętną");
                    string inputDecForBin = Console.ReadLine();
                    if (int.TryParse(inputDecForBin, out int LiczbaDziesiętna))
                    {
                        string WynikBinarny = DecToBin(LiczbaDziesiętna);
                        Console.WriteLine($"Liczba dziesiętna {LiczbaDziesiętna} w systemie binarnym to: {WynikBinarny}");
                    }
                    else
                    {
                        Console.WriteLine("Nie wpisałeś liczby dziesiętnej, podaj liczbę dziesiętną");
                        Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                        Console.ReadKey();
                        goto case 2;
                    }
                    Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                    Console.ReadKey();
                    goto powrót;
                }
            case 3:
                {
                    Console.Clear();
                    Console.WriteLine("Wybrałeś 10 - 16");
                    Console.WriteLine("Wpisz liczbę dziesiętną");
                    string inputDecForHex = Console.ReadLine();
                    if (int.TryParse(inputDecForHex, out int LiczbaDziesiętnaHex))
                    {
                        string WynikHex = DecToHex(LiczbaDziesiętnaHex);
                        Console.WriteLine($"Liczba dziesiętna {LiczbaDziesiętnaHex} w systemie szesnastkowym to: {WynikHex}");
                    }
                    else
                    {
                        Console.WriteLine("Nie wpisałeś liczby dziesiętnej, podaj liczbę dziesiętną");
                        Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                        Console.ReadKey();
                        goto case 3;
                    }
                    Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                    Console.ReadKey();
                    goto powrót;
                }
            case 4:
                {
                    Console.Clear();
                    Console.WriteLine("Wybrałeś 16 - 10");
                    Console.WriteLine("Podaj liczbę Hex'a decymalną");
                    string inputHex = Console.ReadLine();
                    if (!string.IsNullOrEmpty(inputHex))
                    {
                        string LiczbaHex = inputHex.ToUpper();
                        string WynikDec = HexToDec(LiczbaHex);
                        Console.WriteLine($"Liczba szesnastkowa {LiczbaHex} w systemie dziesiętnym to: {WynikDec}");
                    }
                    else
                    {
                        Console.WriteLine("Nie wpisałeś liczby szesnastkowej, podaj liczbę szesnastkową");
                        Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                        Console.ReadKey();
                        goto case 4;
                    }
                    Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                    Console.ReadKey();
                    goto powrót;
                }
            case 5:
                {
                    Console.Clear();
                    Console.WriteLine("Wybrałeś 10 - 8");
                    Console.WriteLine("Wpisz liczbę dziesiętną");
                    string inputDecForOct = Console.ReadLine();
                    if (int.TryParse(inputDecForOct, out int LiczbaDziesiętnaOct))
                    {
                        int WynikOct = DecToOct(LiczbaDziesiętnaOct);
                        Console.WriteLine($"Liczba dziesiętna {LiczbaDziesiętnaOct} w systemie ósemkowym to: {WynikOct}");
                    }
                    else
                    {
                        Console.WriteLine("Nie wpisałeś liczby dziesiętnej, podaj liczbę dziesiętną");
                        Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                        Console.ReadKey();
                        goto case 5;
                    }
                    Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                    Console.ReadKey();
                    goto powrót;
                }
            case 6:
                {
                    Console.Clear();
                    Console.WriteLine("Wybrałeś 8 - 10");
                    Console.WriteLine("Wpisz liczbę ósemkową");
                    string inputOct = Console.ReadLine();
                    if (int.TryParse(inputOct, out int LiczbaOct))
                    {
                        int WynikDec = OctToDec(LiczbaOct);
                        Console.WriteLine($"Liczba ósemkowa {LiczbaOct} w systemie dziesiętnym to: {WynikDec}");
                    }
                    else
                    {
                        Console.WriteLine("Nie wpisałeś liczby ósemkowej, podaj liczbę ósemkową");
                        Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                        Console.ReadKey();
                        goto case 6;
                    }
                    Console.WriteLine("Naciśnij dowolny klawisz, aby kontynuować");
                    Console.ReadKey();
                    goto powrót;
                }
            case 0:
            {
                exit = true;
                break;
            }
        }
    }
}




