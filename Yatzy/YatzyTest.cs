using AwesomeAssertions;
using Yatzy.Categorias;

namespace Yatzy;

public class YatziTest
{
    
    [Theory]
    [InlineData(new[] { 1, 1, 3, 3, 6 }, 14)]
    [InlineData(new[] { 4, 5, 5, 6, 1 }, 21)]
    public void Si_TengoValoresDados_Y_TengoLaCategoria_Chance_Debe_Dar_PuntajeEsperado(int[] valoresDados,
        int puntajeEsperado)
    {
        //Arrange
        var puntaje = new Puntaje(new CategoriaChance());
        var categoria = "chance";

        //Act
        var puntajeCalculado = puntaje.Obtener(new Lanzamiento(valoresDados));
        //Assert
        puntajeCalculado.Should().Be(puntajeEsperado);
    }

    [Theory]
    [InlineData(new[] { 1, 1, 1, 1, 1 }, 50)]
    [InlineData(new[] { 1, 1, 1, 2, 1 }, 0)]
    public void Si_TengoValoresDados_Y_TengoLaCategoria_Yatzy_Debe_Dar_PuntajeEsperado(int[] valoresDados,
        int puntajeEsperado)
    {
        //Arrange
        var puntaje = new Puntaje(new CategoriaYatzy());
        //Act
        var puntajeCalculado = puntaje.Obtener(new Lanzamiento(valoresDados));
        //Assert
        puntajeCalculado.Should().Be(puntajeEsperado);
    }

    [Theory]
    [InlineData(new[] { 1, 1, 2, 4, 4 }, 2, "ones")]
    [InlineData(new[] { 1, 1, 2, 4, 1 }, 3, "ones")]
    [InlineData(new[] { 2, 1, 2, 4, 4 }, 4, "twos")]
    [InlineData(new[] { 2, 1, 2, 5, 2 }, 6, "twos")]
    [InlineData(new[] { 3, 3, 2, 3, 2 }, 9, "threes")]
    [InlineData(new[] { 1, 2, 2, 5, 2 }, 0, "threes")]
    [InlineData(new[] { 3, 3, 3, 3, 2 }, 12, "threes")]
    [InlineData(new[] { 4, 4, 3, 2, 1 }, 8, "fours")]
    [InlineData(new[] { 4, 4, 3, 2, 4 }, 12, "fours")]
    [InlineData(new[] { 4, 5, 3, 2, 1 }, 5, "fives")]
    [InlineData(new[] { 4, 5, 3, 5, 1 }, 10, "fives")]
    [InlineData(new[] { 6, 5, 3, 6, 6 }, 18, "sixes")]
    [InlineData(new[] { 3, 5, 1, 2, 3 }, 0, "sixes")]
    public void Si_TengoValoresDados_Y_TengoAlgunaCategoriaNumerica_Debe_Dar_PuntajeEsperado(int[] valoresDados,
        int puntajeEsperado, string categoria)
    {
        //Arrange
        var puntaje = new Puntaje(new CategoriaNumerica(categoria));
        
        //Act
        var puntajeCalculado = puntaje.Obtener(new Lanzamiento(valoresDados));
        //Assert
        puntajeCalculado.Should().Be(puntajeEsperado);
    }

    [Theory]
    [InlineData(new[] { 1, 5, 3, 6, 6 }, 12)]
    [InlineData(new[] { 1, 2, 3, 4, 5 }, 0)]
    [InlineData(new[] { 1, 1, 3, 2, 2 }, 4)]
    public void Si_TengoValoresDados_Y_TengoLaCategoria_Par_Debe_Dar_PuntajeEsperado(int[] valoresDados,
        int puntajeEsperado)
    {
        //Arrange
        var puntaje = new Puntaje(new CategoriaPar());
        
        //Act
        var puntajeCalculado = puntaje.Obtener(new Lanzamiento(valoresDados));
        //Assert
        puntajeCalculado.Should().Be(puntajeEsperado);
    }

    [Theory]
    [InlineData(new[] { 1,1,2,3,3 }, 8)]
    [InlineData(new[] { 1,1,2,3,4 }, 0)]
    [InlineData(new[] { 1,1,1,1,4 }, 0)]
    public void Si_TengoValoresDados_Y_TengoLaCategoria_Two_Pair_Debe_Dar_PuntajeEsperado(int[] valoresDados, int puntajeEsperado)
    {
        //Arrange
        var puntaje = new Puntaje(new CategoriaDosPares());
        
        //Act
        var puntajeCalculado = puntaje.Obtener(new Lanzamiento(valoresDados));
        //Assert
        puntajeCalculado.Should().Be(puntajeEsperado);
    }

    [Theory]
    [InlineData(new[] { 4, 4, 4, 3, 1}, 12)]
    [InlineData(new[] { 2, 3, 5, 5, 5}, 15)]
    [InlineData(new[] { 2, 3, 5, 5, 1}, 0)]
    public void Si_TengoValoresDados_Y_TengoLaCategoria_Three_Of_A_Kind_Debe_Dar_PuntajeEsperado(int[] valoresDados,
        int puntajeEsperado)
    {
        //Arrange
        var puntaje = new Puntaje(new CategoriaTrio());

        //Act
        var puntajeCalculado = puntaje.Obtener(new Lanzamiento(valoresDados));

        //Assert
        puntajeCalculado.Should().Be(puntajeEsperado);

    }

    [Theory]
    [InlineData(new[] {1 ,1 ,1 ,1 ,3}, 4)]
    public void Si_TengoValoresDados_Y_TengoLaCategoria_Four_Of_A_Kind_Debe_Dar_PuntajeEsperando(int[] valoresDados, int puntajeEsperado)
    {
        //Arrange
        var puntaje = new Puntaje(new CategoriaCuarteto());
        //Act
        var puntajeCalculado = puntaje.Obtener(new Lanzamiento(valoresDados));
        //Assert
        puntajeCalculado.Should().Be(puntajeEsperado);
    }

}

public enum CategoriasNumericas
{
    Ones = 1,
    Twos = 2,
    Threes = 3,
    Fours = 4,
    Fives = 5,
    Sixes = 6
}