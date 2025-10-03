using MediasAPI.Models;

namespace MediasAPI.Services.Interfaces
{
    public interface IIdentifiersDefinition
    {
        void DefineIdentifiers(string averageMethod, Projection projection);
    }
}
