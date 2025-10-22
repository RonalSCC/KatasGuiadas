namespace Yatzy.Categorias;

public class CategoriaCuarteto : ICategoria
{
    public int CalcularPuntaje(Lanzamiento lanzamiento)
    {
        var numeroConCuarteto = lanzamiento.ObtenerNumeroDePrimerCuarteto();

        return numeroConCuarteto * 4;
    }
}