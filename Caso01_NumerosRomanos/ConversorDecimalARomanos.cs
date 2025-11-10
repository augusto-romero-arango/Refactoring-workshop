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
        else if (numero is >10 and <= 19)
        {
            romano = ConvertirEntre1Y19(numero);
        }

        else
            return "XX";

        return romano;
    }

    private static string ConvertirEntre1Y19(int numero)
    {
        string romano;
        string diezEnRomano = "X";
        int diez = 10;
        if (numero > diez + 0 && numero <= diez + 3)
            romano = diezEnRomano + new string('I', numero - diez);
        else if (numero == diez + 4)
            romano = diezEnRomano+"IV";
        else if (numero == diez + 5)
            romano = diezEnRomano+"V";
        else if (numero > diez + 5 && numero <= diez + 8)
            romano = diezEnRomano+"V" + new string('I', numero - diez - 5);
        else
            romano = diezEnRomano+"IX";
        return romano;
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
            romano =  "IX";
        return romano;
    }
}