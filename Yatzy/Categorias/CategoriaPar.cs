namespace Yatzy.Categorias;

public class CategoriaPar : ICategoria
{
    public int CalcularPuntaje(Lanzamiento lanzamiento)
    {
        int numeroConPar = lanzamiento.ObtenerNumeroDePrimerPar();
        
        return numeroConPar * 2;
    }
}