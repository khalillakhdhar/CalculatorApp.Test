using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalculatorApp;

namespace CalculatorApp.Test
{
    public class CalculatorTest
    {

        [Fact]
        public void Add_2_And_3_Should_Return_5()
        {
            // Arrange
            var calculator = new Calculator();
            // Act
            var result = calculator.Add(2, 3);
            // Assert
            Assert.Equal(5, result); //
        }

    }
}
