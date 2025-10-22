namespace Yatzy.Categorias;

public class CategoriaYatzy : ICategoria
{
    public int CalcularPuntaje(int[] lanzamientos)
    {
        var sonTodosIguales = lanzamientos.All(x => x.Equals(lanzamientos[0]));
        return sonTodosIguales ? 50 : 0;
    }
}