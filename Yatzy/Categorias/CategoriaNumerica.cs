namespace Yatzy.Categorias;

public class CategoriaNumerica : ICategoria
{
    private readonly int _numero;

    public CategoriaNumerica(string categoria)
    {
        _numero = categoria switch 
        {
            "ones" => 1,
            "twos" => 2,
            "threes" => 3,
            "fours" => 4,
            "fives" => 5,
            "sixes" => 6
        };
    }

    public int CalcularPuntaje(Lanzamiento lanzamiento)
    {
        IEnumerable<int> numerosIguales = lanzamiento.ObtenerNumerosIgualesSegun(_numero);
        return numerosIguales.Sum();
    }
}