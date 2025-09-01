using System.Collections.Generic;

namespace MagicEntry.Plugins.SheduleParams.Models
{
    /// <summary>
    /// Модель для хранения информации о параметре спецификации.
    /// </summary>
    public class ScheduleParameterInfo
    {
        #region Properties

        /// <summary>
        /// Порядковый номер в спецификации
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Тип параметра (системный, общий, проектный и т.д.)
        /// </summary>
        public string ParameterType { get; set; }

        /// <summary>
        /// Имя параметра
        /// </summary>
        public string ParameterName { get; set; }

        /// <summary>
        /// Определение для системного параметра или GUID для общего
        /// </summary>
        public string Definition { get; set; }

        /// <summary>
        /// Тип параметра: "Тип" или "Экземпляр"
        /// </summary>
        public string InstanceType { get; set; }

        /// <summary>
        /// Список категорий для общих параметров и параметров проекта
        /// </summary>
        public List<string> Categories { get; set; }

        /// <summary>
        /// Список составных параметров для комбинированных параметров
        /// </summary>
        public List<string> CombinedParameters { get; set; }

        /// <summary>
        /// Скрыт ли параметр
        /// </summary>
        public bool IsHidden { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует новый экземпляр информации о параметре спецификации
        /// </summary>
        public ScheduleParameterInfo()
        {
            Categories = new List<string>();
            CombinedParameters = new List<string>();
        }

        #endregion
    }
}
