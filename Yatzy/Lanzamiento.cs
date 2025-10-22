namespace Yatzy;

public class Lanzamiento(int[] resultados)
{
    private readonly List<Dado> _dados = new()
    {
        new Dado(resultados[0]),
        new Dado(resultados[1]),
        new Dado(resultados[2]),
        new Dado(resultados[3]),
        new Dado(resultados[4])
    };

    private IEnumerable<int> ValorDeLosDados => _dados.Select(dado => dado.ObtenerValor());

    public int ObtenerPuntaje()
    {
        return ValorDeLosDados.Sum();
    }

    public bool SonTodosIguales()
    {
        return  ValorDeLosDados.All(valorDelDado => valorDelDado == ValorDeLosDados.First());
    }

    public IEnumerable<int> ObtenerNumerosIgualesSegun(int numero)
    {
        return ValorDeLosDados
                     .Where(valorDelDado => valorDelDado == numero);
    }

    public int ObtenerNumeroDePrimerPar()
    {
        return ValorDeLosDados
            .GroupBy(valorDado => valorDado)
            .Where(grupo => grupo.Count() > 1)
            .Select(grupo => grupo.Key)
            .OrderByDescending(grupo => grupo)
            .FirstOrDefault();
    }

    public int ObtenerNumeroDePrimerTrio()
    {
        return ValorDeLosDados
            .CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 2)
            .Select(conteo => conteo.Key)
            .FirstOrDefault();
    }

    public int ObtenerNumeroDePrimerCuarteto()
    {
        return ValorDeLosDados.CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 3)
            .Select(conteo => conteo.Key)
            .FirstOrDefault();
    }

    public IEnumerable<int> ObtenerPares()
    {
        
        return ValorDeLosDados
            .CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 1)
            .Select(grupo => grupo.Key)
            .ToList();
    }
}

public class Dado(int valor)
{
    public int ObtenerValor() => valor;
}