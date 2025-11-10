namespace Caso01_NumerosRomanos;

public class ConversorDecimalARomanos
{
    public string Convertir(int numero)
    {
        string romano;


        if (numero is > 0 and <= 9)
        {
            romano = ConvertirEntre1Y9(numero);
        }
        else if (numero == 10)
            romano = "X";
        else if (numero is > 10 and <= 19)
        {
            romano = ConvertirEntre1Y19(numero);
        }

        else
            return "XX";

        return romano;
    }

    private static string ConvertirEntre1Y19(int numero)
    {
        int numeroAEvaluar = numero - 10;

        var romano = ConvertirEntre1Y9(numeroAEvaluar);
        
        return "X" + romano;
    }

    private static string ConvertirEntre1Y9(int numero)
    {
        string romano;
        if (numero is > 0 and <= 3)
            romano = new string('I', numero);
        else if (numero == 4)
            romano = "IV";
        else if (numero == 5)
            romano = "V";
        else if (numero is > 5 and <= 8)
            romano = "V" + new string('I', numero - 5);
        else
            romano = "IX";
        return romano;
    }
}