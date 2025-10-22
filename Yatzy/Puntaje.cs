using Yatzy.Categorias;

namespace Yatzy;

public class Puntaje(ICategoria categoria) 
{
    public int Obtener(int[] lanzamientos)
    {
        return categoria.CalcularPuntaje(lanzamientos);
    }
}