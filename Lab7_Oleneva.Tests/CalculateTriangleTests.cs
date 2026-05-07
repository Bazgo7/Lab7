using System.Globalization;
using Xunit;
using Lab7_Oleneva;

namespace Lab7_Oleneva.Tests
{
    public class CalculateTriangleTests
    {
        // Тесты на некорректные входные данные - 3 теста
        [Theory]
        [InlineData("a", "3", "4")]
        [InlineData("3", "b", "4")]
        [InlineData("3", "4", "c")]
        public void CalculateTriangle_InvalidInput_ReturnsError(string a, string b, string c)
        {
            var result = Program.CalculateTriangle(a, b, c);
            
            Assert.Equal("", result.Item1);
            Assert.Equal(new List<(int, int)> { (-2, -2), (-2, -2), (-2, -2) }, result.Item2);
        }

        // Тесты на неположительные числа - 3 теста
        [Theory]
        [InlineData("0", "3", "4")]
        [InlineData("-1", "3", "4")]
        [InlineData("-5", "3", "4")]
        public void CalculateTriangle_NegativeOrZeroInput_ReturnsError(string a, string b, string c)
        {
            var result = Program.CalculateTriangle(a, b, c);
            
            Assert.Equal("", result.Item1);
            Assert.Equal(new List<(int, int)> { (-2, -2), (-2, -2), (-2, -2) }, result.Item2);
        }

        // Тесты на невозможность существования треугольника - 3 теста
        [Theory]
        [InlineData("1", "2", "3")]
        [InlineData("2", "3", "6")]
        [InlineData("5", "10", "16")]
        public void CalculateTriangle_NonExistentTriangle_ReturnsNotTriangle(string a, string b, string c)
        {
            var result = Program.CalculateTriangle(a, b, c);
            
            Assert.Equal("не треугольник", result.Item1);
            Assert.Equal(new List<(int, int)> { (-1, -1), (-1, -1), (-1, -1) }, result.Item2);
        }

        // Тесты на равносторонние треугольники - 3 теста
        [Theory]
        [InlineData("3", "3", "3")]
        [InlineData("5", "5", "5")]
        [InlineData("1.5", "1.5", "1.5")]
        public void CalculateTriangle_EquilateralTriangle_ReturnsCorrectType(string a, string b, string c)
        {
            var result = Program.CalculateTriangle(a, b, c);
            
            Assert.Equal("равносторонний", result.Item1);
            Assert.Equal(3, result.Item2.Count);
        }

        // Тесты на равнобедренные треугольники - 3 теста
        [Theory]
        [InlineData("3", "3", "4")]
        [InlineData("5", "5", "8")]
        [InlineData("2.5", "2.5", "4")]
        public void CalculateTriangle_IsoscelesTriangle_ReturnsCorrectType(string a, string b, string c)
        {
            var result = Program.CalculateTriangle(a, b, c);
            
            Assert.Equal("равнобедренный", result.Item1);
            Assert.Equal(3, result.Item2.Count);
        }

        // Тесты на разносторонние треугольники - 3 теста
        [Theory]
        [InlineData("3", "4", "5")]
        [InlineData("4", "5", "6")]
        [InlineData("6", "8", "10")]
        public void CalculateTriangle_ScaleneTriangle_ReturnsCorrectType(string a, string b, string c)
        {
            var result = Program.CalculateTriangle(a, b, c);
            
            Assert.Equal("разносторонний", result.Item1);
            Assert.Equal(3, result.Item2.Count);
        }

        // Тест на координаты треугольника - 1 тест
        [Fact]
        public void CalculateTriangle_ValidTriangle_ReturnsValidCoordinates()
        {
            var result = Program.CalculateTriangle("3", "4", "5");
            
            Assert.Equal("разносторонний", result.Item1);
            Assert.Equal(3, result.Item2.Count);
            
            // Проверяем, что координаты не отрицательные
            Assert.True(result.Item2[0].Item1 >= 0);
            Assert.True(result.Item2[0].Item2 >= 0);
            Assert.True(result.Item2[1].Item1 >= 0);
            Assert.True(result.Item2[1].Item2 >= 0);
            Assert.True(result.Item2[2].Item1 >= 0);
            Assert.True(result.Item2[2].Item2 >= 0);
        }

        // Тест на граничные случаи - 2 теста
        [Theory]
        [InlineData("0.1", "0.1", "0.1")]
        [InlineData("100", "100", "100")]
        public void CalculateTriangle_BoundaryValues_ReturnsCorrectType(string a, string b, string c)
        {
            var result = Program.CalculateTriangle(a, b, c);
            
            Assert.Equal("равносторонний", result.Item1);
            Assert.Equal(3, result.Item2.Count);
        }

        // Тест на числа с плавающей точкой - 1 тест
        [Fact]
        public void CalculateTriangle_FloatNumbers_ReturnsCorrectType()
        {
            var result = Program.CalculateTriangle("3.14", "3.14", "3.14");
            
            Assert.Equal("равносторонний", result.Item1);
            Assert.Equal(3, result.Item2.Count);
        }
    }
}
