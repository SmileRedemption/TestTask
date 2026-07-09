using System.Collections.Generic;
using Menu.Core;
using StaticData.Menu;
using UnityEngine;

namespace Menu.Services
{
    public class MenuViewDataMapper : IMenuViewDataMapper
    {
        public MenuViewData Map(MenuStaticData config)
        {
            var categories = new List<CategoryViewData>(config.Categories.Count);

            foreach (CategoryConfig categoryConfig in config.Categories)
            {
                var categoryId = new CategoryId(categoryConfig.Id);

                var levels = new List<LevelPlateViewData>(categoryConfig.Levels.Count);
                foreach (LevelConfig levelConfig in categoryConfig.Levels)
                {
                    var levelId = LevelId.Create(categoryId, levelConfig.Id);
                    var color = ParseColor(levelConfig.ColorHex);
                    levels.Add(new LevelPlateViewData(levelId, color));
                }

                categories.Add(new CategoryViewData(
                    categoryId,
                    categoryConfig.Title,
                    categoryConfig.IconKey,
                    levels));
            }

            return new MenuViewData(config.Header, categories);
        }

        private static Color ParseColor(string hex) =>
            ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
    }
}
