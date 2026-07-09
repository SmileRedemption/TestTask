using Menu;
using Menu.Core;
using UnityEngine;

namespace Services.LevelService
{
    public class DebugLevelLauncher : ILevelLauncher
    {
        public void Launch(LevelId levelId) =>
            Debug.Log($"[Menu] Selected level: {levelId}");
    }
}
