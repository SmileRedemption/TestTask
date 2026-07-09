using System;
using System.Collections.Generic;

namespace StaticData.Menu
{
    [Serializable]
    public class CategoryConfig
    {
        public string Id;
        public string Title;
        public string IconKey;
        public string TaskVoiceKey;
        public List<LevelConfig> Levels = new List<LevelConfig>();
    }
}