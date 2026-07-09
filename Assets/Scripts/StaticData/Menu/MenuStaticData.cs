using System;
using System.Collections.Generic;

namespace StaticData.Menu
{
    [Serializable]
    public class MenuStaticData
    {
        public string Header = "Games";
        public List<CategoryConfig> Categories = new List<CategoryConfig>(); 
    }
}