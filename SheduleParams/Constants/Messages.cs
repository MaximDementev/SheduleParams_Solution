namespace MagicEntry.Plugins.SheduleParams.Constants
{
    /// <summary>
    /// Статический класс для хранения всех сообщений плагина.
    /// </summary>
    public static class Messages
    {
        #region Error Messages

        public const string ErrorTitle = "Ошибка SheduleParams";
        public const string NotScheduleViewError = "Плагин работает только со спецификациями. Откройте спецификацию и повторите попытку.";
        public const string ExecutionError = "Ошибка при выполнении плагина: {0}";
        public const string AnalysisError = "Ошибка при анализе параметров спецификации: {0}";
        public const string NoActiveDocument = "Нет активного документа";
        public const string CommandExecutionError = "Ошибка при выполнении команды: {0}";

        #endregion

        #region Info Messages

        public const string InfoTitle = "Информация SheduleParams";
        public const string AnalysisComplete = "Анализ параметров спецификации завершен";

        #endregion

        #region Form Messages

        public const string FormTitle = "Параметры спецификации";
        public const string CloseButtonText = "Закрыть";

        #endregion

        #region Column Headers

        public const string OrderColumnHeader = "№";
        public const string TypeColumnHeader = "Тип параметра";
        public const string NameColumnHeader = "Имя параметра";
        public const string DefinitionColumnHeader = "Определение/GUID";
        public const string InstanceTypeColumnHeader = "Тип/Экземпляр";
        public const string CategoriesColumnHeader = "Категории";
        public const string CombinedParamsColumnHeader = "Составные параметры";
        public const string HiddenColumnHeader = "Скрыт";

        #endregion
    }
}
