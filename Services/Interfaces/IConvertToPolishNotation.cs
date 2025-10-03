using System.Collections.Generic;

namespace MediasAPI.Services.Interfaces
{
    public interface IConvertToPolishNotation
    {
        List<string> ConvertToPolishNotation(string averageMethod);
    }
}
