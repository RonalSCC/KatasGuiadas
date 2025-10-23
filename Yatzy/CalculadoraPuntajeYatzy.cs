namespace Yatzy;

public class CalculadoraPuntajeYatzy
{
    public int CalcularPuntaje(int[] lanzamiento, string categoria)
    {
        return categoria switch
        {
            "yatzy" => CalcularYatzy(lanzamiento),
            "ones" => CalcularNumericas(lanzamiento, CategoriasNumericas.Ones),
            "twos" => CalcularNumericas(lanzamiento, CategoriasNumericas.Twos),
            "threes" => CalcularNumericas(lanzamiento, CategoriasNumericas.Threes),
            "fours" => CalcularNumericas(lanzamiento, CategoriasNumericas.Fours),
            "fives" => CalcularNumericas(lanzamiento, CategoriasNumericas.Fives),
            "sixes" => CalcularNumericas(lanzamiento, CategoriasNumericas.Sixes),
            "pair" => CalcularPares(lanzamiento),
            "two pairs" => CalcularDosPares(lanzamiento),
            "three of a kind" => CalcularTrio(lanzamiento),
            "four of a kind" => CalcularCuarteto(lanzamiento),
            "small straight" => CalcularEscaleraCorta(lanzamiento),
            "large straight" => CalcularEscaleraLarga(lanzamiento),
            "full house" => CalcularCasaLlena(lanzamiento),
            "chance" => CalcularChance(lanzamiento),
        };
    }

    private static int CalcularChance(int[] lanzamiento)
    {
        return lanzamiento.Sum();
    }
    
    private static int CalcularNumericas(int[] lanzamiento, CategoriasNumericas tipoCategoria)
    {
        return lanzamiento.Where(w => w == (int)tipoCategoria).Sum();
    }
    
    private static int CalcularPares(int[] lanzamiento)
    {
        var mayorParEncontrado = ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(lanzamiento, 2);
        return mayorParEncontrado * 2;
    }
    
    private int CalcularDosPares(int[] lanzamiento)
    {
        var listaPares = lanzamiento
            .CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 1)
            .Select(grupo => grupo.Key)
            .ToList();

        return listaPares.Count == 2 ? listaPares.Select(pares => pares * 2).Sum() : 0;
    }
    
    private static int CalcularTrio(int[] lanzamiento)
    {
        var valorTrio = ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(lanzamiento, 3);

        return valorTrio * 3;
    }
    
    private int CalcularCuarteto(int[] lanzamiento)
    {
        var valorCuarteto = ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(lanzamiento, 4);

        return valorCuarteto * 4;
    }
    
    private static int ObtenerElValorDelDadoSegunLaCantidadDeRepeticiones(int[] lanzamiento, int cantidadDeApariciones)
    {
        return lanzamiento.CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value >= cantidadDeApariciones)
            .Select(conteo => conteo.Key)
            .OrderByDescending(conteo => conteo)
            .FirstOrDefault();
    }
    
    private static int CalcularYatzy(int[] lanzamiento)
    {
        var sonTodosIguales = lanzamiento.All(x => x.Equals(lanzamiento[0]));
        return sonTodosIguales ? 50 : 0;
    }
    
    private int CalcularCasaLlena(int[] lanzamiento)
    {
        var puntajeTrio = CalcularTrio(lanzamiento);
        var puntajePar = lanzamiento
            .CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value == 2)
            .Select(par => par.Key * 2)
            .FirstOrDefault() ;
        
        return (puntajeTrio == 0 || puntajePar == 0) ? 0 : lanzamiento.Sum();
    }

    private int CalcularEscaleraCorta(int[] lanzamiento)
    {
        var esEscaleraCorta = lanzamiento.Order().SequenceEqual([1, 2, 3, 4, 5]);

        return esEscaleraCorta ? 15 : 0;
    }
    
    private int CalcularEscaleraLarga(int[] lanzamiento)
    {
        var esEscaleraLarga = lanzamiento.Order().SequenceEqual([2,3,4,5,6]);
        return esEscaleraLarga ? 20 : 0;
    }

}