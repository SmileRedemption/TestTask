using System;
using Menu.Core;
using Services.StaticData;
using StaticData.Menu;

namespace Services.LevelService
{
    public class LevelSession : ILevelSession
    {
        private const char Separator = ':';

        private readonly IStaticDataService _staticDataService;

        private int _levelIndex;

        public LevelSession(IStaticDataService staticDataService)
        {
            _staticDataService = staticDataService;
        }

        public CategoryConfig Category { get; private set; }

        public LevelConfig Level => Category.Levels[_levelIndex];

        public void Setup(LevelId levelId)
        {
            string value = levelId.Value;
            int separatorIndex = value.IndexOf(Separator);

            if (separatorIndex <= 0)
                throw new ArgumentException($"Unexpected LevelId format: '{value}'", nameof(levelId));

            string categoryId = value.Substring(0, separatorIndex);
            int levelNumber = int.Parse(value.Substring(separatorIndex + 1));

            Category = FindCategory(categoryId);
            _levelIndex = FindLevelIndex(Category, levelNumber);
        }

        public void MoveNextLevel() =>
            _levelIndex = (_levelIndex + 1) % Category.Levels.Count;

        private CategoryConfig FindCategory(string categoryId)
        {
            foreach (CategoryConfig category in _staticDataService.MenuStaticData.Categories)
            {
                if (category.Id == categoryId)
                    return category;
            }

            throw new InvalidOperationException($"Category '{categoryId}' is not present in menu config.");
        }

        private static int FindLevelIndex(CategoryConfig category, int levelNumber)
        {
            for (int i = 0; i < category.Levels.Count; i++)
            {
                if (category.Levels[i].Id == levelNumber)
                    return i;
            }

            throw new InvalidOperationException(
                $"Level '{levelNumber}' is not present in category '{category.Id}'.");
        }
    }
}
