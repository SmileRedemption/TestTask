using Menu.Core;
using StaticData.Menu;

namespace Services.LevelService
{
    public interface ILevelSession
    {
        CategoryConfig Category { get; }
        LevelConfig Level { get; }
        void Setup(LevelId levelId);
        void MoveNextLevel();
    }
}
