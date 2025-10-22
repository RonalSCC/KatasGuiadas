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

    public int CalcularPuntaje(int[] lanzamientos)
    {
        return lanzamientos.Where(w => w == _numero).Sum();
    }
}