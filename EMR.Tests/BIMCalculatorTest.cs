namespace EMR.Tests
{
    public class BIMCalculatorTest
    {
        // Naming of test consist of 3 parts (MethodName_Condition_Result)
        [Fact]
        public void CalculateBIM_WhenWeightAndHeightGreaterThanZero_Correctly()
        {
            // Arrange (sut = subject under test)
            var sut = new BIMCalculator();

            // Act
            var result = Math.Round(sut.CalculateBIM(1.80, 90), 2);

            // Assert
            Assert.Equal(27.78, result);
        }

        [Fact]
        public void CalculateBIM_WhenWeightAndHeightEqualZero_Correctly()
        {
            // Arrange (sut = subject under test)
            var sut = new BIMCalculator();

            // Act
            var result = Math.Round(sut.CalculateBIM(0, 0), 2);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void CalculateBIM_WhenWeightEqualZeroAndHeightnotEqualZero_Correctly()
        {
            // Arrange (sut = subject under test)
            var sut = new BIMCalculator();

            // Act
            var result = Math.Round(sut.CalculateBIM(0, 180), 2);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void CalculateBIM_WhenWeightNotEqualZeroAndHeightEqualZero_Correctly()
        {
            // Arrange (sut = subject under test)
            var sut = new BIMCalculator();

            // Act
            var result = Math.Round(sut.CalculateBIM(80, 0), 2);

            // Assert
            Assert.Equal(0, result);
        }
    }
}
