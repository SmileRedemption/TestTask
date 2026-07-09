using System.Collections.Generic;

namespace Menu
{
    public class MenuViewData
    {
        public string Title { get; }
        public IReadOnlyList<CategoryViewData> Categories { get; }

        public MenuViewData(
            string title,
            IReadOnlyList<CategoryViewData> categories)
        {
            Title = title;
            Categories = categories;
        }
    }
}