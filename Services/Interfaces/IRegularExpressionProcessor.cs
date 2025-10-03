using System.Collections.Generic;

namespace MediasAPI.Services.Interfaces
{
    public interface IRegularExpressionProcessor
    {
        List<string> CompileRegex(string averageMethod);
    }
}
