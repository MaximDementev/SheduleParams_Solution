using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace MagicEntry.Plugins.SheduleParams.Models
{
    /// <summary>
    /// Данные для резервного копирования общих параметров
    /// </summary>
    public class SharedParameterBackupData
    {
        /// <summary>
        /// GUID параметра
        /// </summary>
        public string Guid { get; set; } = string.Empty;

        /// <summary>
        /// Имя параметра
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Назначенные категории
        /// </summary>
        public List<string> Categories { get; set; } = new List<string>();

        /// <summary>
        /// Тип параметра (Instance/Type)
        /// </summary>
        public string InstanceType { get; set; } = string.Empty;

        /// <summary>
        /// Группа параметра
        /// </summary>
        public string ParameterGroup { get; set; } = string.Empty;

        /// <summary>
        /// Тип данных параметра
        /// </summary>
        public string DataType { get; set; } = string.Empty;
    }
}
