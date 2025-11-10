namespace Caso01_NumerosRomanos;

public class ConversorDecimalARomanos
{
    public string Convertir(int numero)
    {
        string romano;

        if (numero is > 0 and <= 9)
        {
            romano = ConvertirUnidadesARomano(numero);
        }
        else if (numero is >= 10 and <= 19)
        {
            int numeroAEvaluar = numero - 10;

            romano = "X" + ConvertirUnidadesARomano(numeroAEvaluar);
        }
        else
        {
            int numeroAEvaluar = numero - 20;

            romano = "XX" + ConvertirUnidadesARomano(numeroAEvaluar);
        }


        return romano;
    }

    private static string ConvertirUnidadesARomano(int numero)
    {
        return numero switch
        {
            > 0 and <= 3 => new string('I', numero),
            4 => "IV",
            5 => "V",
            > 5 and <= 8 => "V" + new string('I', numero - 5),
            9 => "IX",
            _ => ""
        };
    }
}