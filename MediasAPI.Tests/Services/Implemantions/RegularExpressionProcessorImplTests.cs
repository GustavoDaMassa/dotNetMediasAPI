
using MediasAPI.Services.Impl;

namespace MediasAPI.Tests.Services.Implementations
{
    public class RegularExpressionProcessorImplTests
    {
        private readonly RegularExpressionProcessorImpl _service;

        public RegularExpressionProcessorImplTests()
        {
            _service = new RegularExpressionProcessorImpl();
        }

        [Theory]
        [InlineData("P1+P2", new[] { "P1", "+", "P2" })]
        [InlineData("(P1*0.4)+(P2*0.6)", new[] { "(", "P1", "*", "0.4", ")", "+", "(", "P2", "*", "0.6", ")" })]
        [InlineData("(P1;P2;P3)@M[2]", new[] { "(", "P1", ";", "P2", ";", "P3", ")", "@M[2]" })]
        [InlineData("Prova[8] + Teste[2]", new[] { "Prova[8]", "+", "Teste[2]" })]
        public void CompileRegex_ShouldCorrectlyTokenizeValidExpressions(string expression, string[] expectedTokens)
        {
            // Act
            var result = _service.CompileRegex(expression);

            // Assert
            Assert.Equal(expectedTokens, result);
        }

        [Theory]
        [InlineData("P1 ^ P2")] // Invalid operator
        [InlineData("P1 # P2")] // Invalid operator
        public void CompileRegex_ShouldThrowArgumentException_ForInvalidExpressions(string expression)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => _service.CompileRegex(expression));
        }
    }
}
