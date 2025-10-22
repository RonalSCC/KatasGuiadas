namespace Yatzy.Categorias;

public class CategoriaDosPares : ICategoria {
    public int CalcularPuntaje(int[] lanzamientos)
    {
        var listaPares = lanzamientos
            .CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 1)
            .Select(grupo => grupo.Key)
            .ToList();
        
        return listaPares.Count == 2 ? listaPares.Select(pares => pares * 2).Sum() : 0;
    }
}