using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MediasAPI.Services.Interfaces;

namespace MediasAPI.Services.Impl
{
    public class RegularExpressionProcessorImpl : IRegularExpressionProcessor
    {
        public List<string> CompileRegex(string averageMethod)
        {
            string doubleRegex = @"(\d+(([.,])?\d+)?)";
            string operatorsRegex = @"\+\-\*\/";
            string featuresRegex = "@M";

            string coefficientsRegex = $@"^{doubleRegex}(?=[{operatorsRegex}])|(?<=[{operatorsRegex}\(;]){doubleRegex}(?=[{operatorsRegex}\);])|(?<=[{operatorsRegex}]){doubleRegex}$";
            string delimitersRegex = $@"[{operatorsRegex}\(\)\;]|(?<=[{operatorsRegex}\)\(;]){featuresRegex}(\[\d+\]\()?|^{featuresRegex}(\[\d+\]\()?";
            string identifierRegex = $@"(?<!@)\w*[A-Za-z]\w*(\[{doubleRegex}\])?";

            string regexPattern = $"{coefficientsRegex}|{delimitersRegex}|{identifierRegex}";

            Regex pattern = new Regex(regexPattern);
            var cleanedMethod = averageMethod.Replace(" ", "");

            List<string> methodTokens = new List<string>();
            MatchCollection matches = pattern.Matches(cleanedMethod);

            foreach (Match match in matches)
            {
                methodTokens.Add(match.Value);
            }

            // Validar se a fórmula não possui termos inválidos
            string remaining = pattern.Replace(cleanedMethod, "");
            if (!string.IsNullOrEmpty(remaining))
            {
                throw new ArgumentException(
                    "Method for calculating averages not accepted, formula terms are invalid: " + remaining.Replace("-", "")
                );
            }

            return methodTokens;
        }
    }
}
