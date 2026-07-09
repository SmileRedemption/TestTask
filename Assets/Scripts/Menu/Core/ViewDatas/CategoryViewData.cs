using System.Collections.Generic;
using Menu.Core;

namespace Menu
{
    public class CategoryViewData
    {
        public CategoryId Id { get; }
        public string Title { get; }
        public string IconKey { get; }
        public IReadOnlyList<LevelPlateViewData> Levels { get; }

        public CategoryViewData(
            CategoryId id,
            string title,
            string iconKey,
            IReadOnlyList<LevelPlateViewData> levels)
        {
            Id = id;
            Title = title;
            IconKey = iconKey;
            Levels = levels;
        }
    }
}
