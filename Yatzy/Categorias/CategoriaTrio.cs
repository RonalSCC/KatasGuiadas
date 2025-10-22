namespace Yatzy.Categorias;

public class CategoriaTrio : ICategoria
{
    public int CalcularPuntaje(Lanzamiento lanzamiento)
    {
        int numeroConTrio = lanzamiento.ObtenerNumeroDePrimerTrio();

        return numeroConTrio * 3;
    }
}