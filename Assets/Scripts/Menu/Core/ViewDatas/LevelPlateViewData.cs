using Menu.Core;
using UnityEngine;

namespace Menu
{
    public class LevelPlateViewData
    {
        public LevelId Id { get; }
        public Color IconColor { get; }

        public LevelPlateViewData(LevelId id, Color iconColor)
        {
            Id = id;
            IconColor = iconColor;
        }
    }
}
