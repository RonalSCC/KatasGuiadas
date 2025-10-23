namespace Yatzy;

public class Lanzamiento(int[] resultadoDeLosDados)
{
    private int[] _resultadoDeLosDados = resultadoDeLosDados;

    public int ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(int cantidadDeApariciones)
    {
        return _resultadoDeLosDados.CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value >= cantidadDeApariciones)
            .Select(conteo => conteo.Key)
            .OrderByDescending(conteo => conteo)
            .FirstOrDefault();
    }


    public int ObtenerSumaDeLosDados()
    {
        return _resultadoDeLosDados.Sum();
    }

    public List<int> ObtenerListaDePares()
    {
        return _resultadoDeLosDados
            .CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 1)
            .Select(grupo => grupo.Key)
            .ToList();
    }

    public bool EsEscaleraLarga()
    {
        return _resultadoDeLosDados.Order().SequenceEqual([2,3,4,5,6]);
    }

    public bool EsEscaleraCorta()
    {
        return _resultadoDeLosDados.Order().SequenceEqual([1, 2, 3, 4, 5]);
    }

    public bool SonTodosIguales()
    {
        return _resultadoDeLosDados.All(x => x.Equals(_resultadoDeLosDados[0]));
    }

    public bool EsParEstricto()
    {
        return _resultadoDeLosDados
            .CountBy(valorDado => valorDado)
            .Any(conteo => conteo.Value == 2);
    }

    public int SumarRepeticiones(int resultadoDelDado)
    {
        return _resultadoDeLosDados.Where(resultado => resultado == resultadoDelDado).Sum();
    }
}