namespace Yatzy.Categorias;

public class CategoriaYatzy : ICategoria
{
    public int CalcularPuntaje(Lanzamiento lanzamiento)
    {
        var sonIguales = lanzamiento.SonTodosIguales();
        return sonIguales ? 50 : 0;
    }
}