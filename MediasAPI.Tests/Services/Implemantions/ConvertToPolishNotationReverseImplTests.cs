
using MediasAPI.Services.Impl;
using MediasAPI.Services.Interfaces;
using Moq;

namespace MediasAPI.Tests.Services.Implementations
{
    public class ConvertToPolishNotationReverseImplTests
    {
        private readonly Mock<IRegularExpressionProcessor> _mockRegexProcessor;

        public ConvertToPolishNotationReverseImplTests()
        {
            _mockRegexProcessor = new Mock<IRegularExpressionProcessor>();
        }

        [Theory]
        [InlineData("P1+P2", new[] { "P1", "+", "P2" }, new[] { "P1", "P2", "+" })]
        [InlineData("P1*P2+P3", new[] { "P1", "*", "P2", "+", "P3" }, new[] { "P1", "P2", "*", "P3", "+" })]
        [InlineData("P1*(P2+P3)", new[] { "P1", "*", "(", "P2", "+", "P3", ")" }, new[] { "P1", "P2", "P3", "+", "*" })]
        [InlineData("(P1;P2;P3)@M[2]", new[] { "(", "P1", ";", "P2", ";", "P3", ")", "@M[2]" }, new[] { "P1", "P2", "P3", "@M[2]" })]
        [InlineData("P1*0.4+P2*0.6", new[] { "P1", "*", "0.4", "+", "P2", "*", "0.6" }, new[] { "P1", "0.4", "*", "P2", "0.6", "*", "+" })]
        public void ConvertToPolishNotation_ShouldReturnCorrectPolishNotation(string expression, string[] tokens, string[] expected)
        {
            // Arrange
            _mockRegexProcessor.Setup(p => p.CompileRegex(expression)).Returns(tokens.ToList());
            var service = new ConvertToPolishNotationReverseImpl(_mockRegexProcessor.Object);

            // Act
            var result = service.ConvertToPolishNotation(expression);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
