using FourierSeriesCalculator;
using Xunit;
using System;

namespace FourierSeriesCalculator.Tests
{
    public class Test
    {
        [Fact]
        public void CalculateByLoop_AtZero_ReturnsNearZero()
        {
           
            var calculator = new FourierSeriesCalculator();
            double x = 0.0;
            // Використовуємо N=50
            int n = 100;
            double expected = 0.0; // |x| = |0| = 0
          
            double actual = calculator.CalculateByLoop(x, n);

            Assert.Equal(expected, actual, 2);
        }
    }
}