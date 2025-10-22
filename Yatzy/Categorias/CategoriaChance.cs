namespace Yatzy.Categorias;

public class CategoriaChance : ICategoria
{
    public int CalcularPuntaje(int[] lanzamientos)
    {
        return lanzamientos.Sum();
    }

    public int CalcularPuntaje(Lanzamiento lanzamiento)
    {
        return lanzamiento.ObtenerPuntaje();
    }
}