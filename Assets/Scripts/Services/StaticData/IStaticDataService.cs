using Cysharp.Threading.Tasks;
using StaticData.Menu;
using StaticData.Tracing;

namespace Services.StaticData
{
    public interface IStaticDataService
    {
        UniTask InitializeAsync();
        MenuStaticData MenuStaticData { get; }
        TracingStaticData TracingStaticData { get; }
        FigureConfig GetFigure(string key);
    }
}