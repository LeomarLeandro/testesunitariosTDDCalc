using NewTalents;

namespace TestNewTalent
{
    public class UnitTest1
    {

        public Calculadora construirClasse() 
        {
            string data = "04/11/20251";
            Calculadora calc = new Calculadora("04/11/2025");

            return calc;
        }

        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(5, 4, 9)]
        public void TestSomar(int val1, int val2, int resultado)
        {
            Calculadora calc = construirClasse();

            int resultadoCalculadora = calc.Somar(val1, val2);

            Assert.Equal(resultadoCalculadora, resultado);
        }

        [Theory]
        [InlineData(2, 1, 1)]
        [InlineData(5, 4, 1)]
        public void TestSubtrair(int val1, int val2, int resultado)
        {
            Calculadora calc = construirClasse();

            int resultadoCalculadora = calc.Subtrair(val1, val2);

            Assert.Equal(resultadoCalculadora, resultado);
        }

        [Theory]
        [InlineData(2, 2, 4)]
        [InlineData(5, 4, 20)]
        public void TestMultiplicar(int val1, int val2, int resultado)
        {
            Calculadora calc = construirClasse();

            int resultadoCalculadora = calc.Multiplicar(val1, val2);

            Assert.Equal(resultadoCalculadora, resultado);
        }

        [Theory]
        [InlineData(6, 2, 3)]
        [InlineData(10, 5, 2)]
        public void TestDividir(int val1, int val2, int resultado)
        {
            Calculadora calc = construirClasse();

            int resultadoCalculadora = calc.Dividir(val1, val2);

            Assert.Equal(resultadoCalculadora, resultado);
        }

        [Fact]
        public void TestarDivisaoporZero() 
        {
            Calculadora calc = construirClasse();

            Assert.Throws<DivideByZeroException>(
                () => calc.Dividir(3, 0)
             );
        }

        [Fact]
        public void TestarHistorico()
        {
            Calculadora calc = construirClasse();

            calc.Somar(1, 3);
            calc.Subtrair(1, 3);
            calc.Multiplicar(4, 2);
            calc.Multiplicar(5, 2);

            var lista = calc.Historico();

            Assert.NotEmpty(lista);
            Assert.Equal(3, lista.Count);
        }


    }
}
