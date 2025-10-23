namespace Yatzy;

public class CalculadoraPuntajeYatzy(Lanzamiento lanzamiento)
{
    private readonly Lanzamiento _lanzamiento = lanzamiento;

    public int CalcularPuntaje(string categoria)
    {
        return categoria switch
        {
            "yatzy" => CalcularYatzy(),
            "ones" => _lanzamiento.SumarRepeticiones(1),
            "twos" => _lanzamiento.SumarRepeticiones(2),
            "threes" => _lanzamiento.SumarRepeticiones(3),
            "fours" => _lanzamiento.SumarRepeticiones(4),
            "fives" => _lanzamiento.SumarRepeticiones(5),
            "sixes" => _lanzamiento.SumarRepeticiones(6),
            "pair" => CalcularPares(),
            "two pairs" => CalcularDosPares(),
            "three of a kind" => CalcularTrio(),
            "four of a kind" => CalcularCuarteto(),
            "small straight" => CalcularEscaleraCorta(),
            "large straight" => CalcularEscaleraLarga(),
            "full house" => CalcularCasaLlena(),
            "chance" => CalcularChance(),
        };
    }

    private int CalcularChance()
    {
        return _lanzamiento.ObtenerSumaDeLosDados();
    }
    
    private int CalcularPares()
    {
        var mayorParEncontrado = _lanzamiento.ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(2);
        return mayorParEncontrado * 2;
    }
    
    private int CalcularDosPares()
    {
        var listaPares = _lanzamiento.ObtenerListaDePares(); 
        return listaPares.Count == 2 ? listaPares.Select(pares => pares * 2).Sum() : 0;
    }
    
    private int CalcularTrio()
    {
        var valorTrio = _lanzamiento.ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(3);
        return valorTrio * 3;
    }
    
    private int CalcularCuarteto()
    {
        var valorCuarteto = _lanzamiento.ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(4);
        return valorCuarteto * 4;
    }
    
    private int CalcularYatzy()
    {
        var sonTodosIguales = _lanzamiento.SonTodosIguales();
        return sonTodosIguales ? 50 : 0;
    }
    
    private int CalcularCasaLlena()
    {
        var puntajeTrio = CalcularTrio();
        var esParEstricto = _lanzamiento.EsParEstricto();
        
        return (puntajeTrio == 0 || !esParEstricto) ? 0 : _lanzamiento.ObtenerSumaDeLosDados();
    }

    private int CalcularEscaleraCorta()
    {
        var esEscaleraCorta = _lanzamiento.EsEscaleraCorta();

        return esEscaleraCorta ? 15 : 0;
    }
    
    private int CalcularEscaleraLarga()
    {
        var esEscaleraLarga = _lanzamiento.EsEscaleraLarga();
        return esEscaleraLarga ? 20 : 0;
    }

}