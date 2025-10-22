using Yatzy.Categorias;

namespace Yatzy;

public class Puntaje(ICategoria categoria) 
{
    public int Obtener(Lanzamiento lanzamiento)
    {
        return categoria.CalcularPuntaje(lanzamiento);
    }
}