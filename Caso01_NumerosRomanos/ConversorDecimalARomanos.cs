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
       
        else if (numero is >= 10 and <= 19)
        {
            int numeroAEvaluar = numero - 10;

            romano = "X" + ConvertirEntre1Y9(numeroAEvaluar);
        }

        else
            return "XX";

        return romano;
    }

    private static string ConvertirEntre1Y9(int numero)
    {
        string romano = numero switch
        {
            > 0 and <= 3 => new string('I', numero),
            4 => "IV",
            5 => "V",
            > 5 and <= 8 => "V" + new string('I', numero - 5),
            _ => "IX"
        };
        return romano;
    }
}