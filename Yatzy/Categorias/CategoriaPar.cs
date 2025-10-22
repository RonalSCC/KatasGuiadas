namespace Yatzy.Categorias;

public class CategoriaPar : ICategoria
{
    public int CalcularPuntaje(int[] lanzamientos)
    {
        var primerParEncontrado = lanzamientos
            .GroupBy(valorDado => valorDado)
            .Where(grupo => grupo.Count() > 1)
            .Select(grupo => grupo.Key)
            .OrderByDescending(grupo => grupo)
            .FirstOrDefault();
        
        return primerParEncontrado * 2;
    }
}