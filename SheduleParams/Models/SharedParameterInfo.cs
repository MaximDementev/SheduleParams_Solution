using System;

namespace MagicEntry.Plugins.SheduleParams.Models
{
    /// <summary>
    /// Информация о параметре из файла общих параметров
    /// </summary>
    public class SharedParameterInfo
    {
        public string GUID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public string DataType { get; set; } = string.Empty;
        public string DataCategory { get; set; } = string.Empty;
    }
}
