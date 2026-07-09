using Menu;
using Menu.Core;

namespace Services.LevelService
{
    public interface ILevelLauncher
    {
        void Launch(LevelId levelId);
    }
}
