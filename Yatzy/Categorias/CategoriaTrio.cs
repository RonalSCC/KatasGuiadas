namespace Yatzy.Categorias;

public class CategoriaTrio : ICategoria
{
    public int CalcularPuntaje(int[] lanzamientos)
    {
        var valorTrio = lanzamientos.CountBy(valorDado => valorDado)
            .Where(conteo => conteo.Value > 2)
            .Select(conteo => conteo.Key)
            .FirstOrDefault();

        return valorTrio * 3;
    }
}