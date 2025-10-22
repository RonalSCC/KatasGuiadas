namespace Yatzy.Categorias;

public class CategoriaDosPares : ICategoria {
    public int CalcularPuntaje(Lanzamiento lanzamiento)
    {
        IEnumerable<int> paresEncontrados = lanzamiento.ObtenerPares();
        
        return paresEncontrados.Count() == 2 ? paresEncontrados.Select(pares => pares * 2).Sum() : 0;
    }
}