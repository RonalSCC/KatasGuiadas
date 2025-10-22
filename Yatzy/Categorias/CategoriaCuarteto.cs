namespace Yatzy.Categorias;

public class CategoriaCuarteto : ICategoria
{
    public int CalcularPuntaje(int[] lanzamientos)
    {
        var valorCuarteto = lanzamientos.CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 3)
            .Select(conteo => conteo.Key)
            .FirstOrDefault();

        return valorCuarteto * 4;
    }
}