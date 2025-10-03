using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MediasAPI.Services.Interfaces;

namespace MediasAPI.Services.Impl
{
    public class ConvertToPolishNotationReverseImpl : IConvertToPolishNotation
    {
        private readonly IRegularExpressionProcessor _regularExpressionProcessor;

        public ConvertToPolishNotationReverseImpl(IRegularExpressionProcessor regularExpressionProcessor)
        {
            _regularExpressionProcessor = regularExpressionProcessor;
        }

        public List<string> ConvertToPolishNotation(string averageMethod)
        {
            var methodTokens = _regularExpressionProcessor.CompileRegex(averageMethod);
            var stack = new Stack<string>();
            var polishNotation = new List<string>();

            foreach (var token in methodTokens)
            {
                if (stack.Count == 0 && Regex.IsMatch(token, @"[*+/\-]|@M(\[\d+]?)?"))
                {
                    stack.Push(token);
                }
                else
                {
                    if (Regex.IsMatch(token, @"[+\-]"))
                    {
                        while (stack.Count > 0)
                        {
                            var peek = stack.Peek();
                            if (Regex.IsMatch(peek, @";|\(|@M(\[\d+]?)?"))
                                break;

                            polishNotation.Add(stack.Pop());
                        }
                        stack.Push(token);
                    }
                    else if (Regex.IsMatch(token, @"[*/]"))
                    {
                        while (stack.Count > 0 && Regex.IsMatch(stack.Peek(), @"[*/]"))
                            polishNotation.Add(stack.Pop());

                        stack.Push(token);
                    }
                    else if (Regex.IsMatch(token, @";|\(|@M(\[\d+]?)?"))
                    {
                        stack.Push(token);
                    }
                    else if (Regex.IsMatch(token, @"\)"))
                    {
                        while (!Regex.IsMatch(stack.Peek(), @"\(|@M(\[\d+]?)?"))
                            polishNotation.Add(stack.Pop());

                        if (Regex.IsMatch(stack.Peek(), @"\("))
                            stack.Pop();
                        else if (Regex.IsMatch(stack.Peek(), @"@M(\[\d+]?)?"))
                            polishNotation.Add(stack.Pop());
                    }
                    else
                    {
                        polishNotation.Add(token);
                    }
                }
            }

            while (stack.Count > 0)
            {
                if (Regex.IsMatch(stack.Peek(), @"\("))
                    stack.Pop();
                else
                    polishNotation.Add(stack.Pop());
            }

            return polishNotation;
        }
    }
}
