using System;
using System.IO;
using System.Text.Json;

namespace MagicEntry.Plugins.SheduleParams.Services
{
    /// <summary>
    /// Класс для работы с настройками плагина
    /// </summary>
    public static class PluginSettings
    {
        #region Constants

        private static readonly string SettingsFileName = "SheduleParamsSettings.json";
        private static readonly string SettingsDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MagicEntry",
            "SheduleParams");

        #endregion

        #region Properties

        private static string SettingsFilePath => Path.Combine(SettingsDirectory, SettingsFileName);

        #endregion

        #region Public Methods

        /// <summary>
        /// Загружает настройки из файла (статический метод для совместимости)
        /// </summary>
        public static PluginSettingsData Load()
        {
            return LoadSettings();
        }

        /// <summary>
        /// Сохраняет настройки в файл (статический метод для совместимости)
        /// </summary>
        public static void Save(PluginSettingsData settings)
        {
            SaveSettings(settings);
        }

        /// <summary>
        /// Загружает настройки из файла
        /// </summary>
        public static PluginSettingsData LoadSettings()
        {
            try
            {
                if (!File.Exists(SettingsFilePath))
                    return new PluginSettingsData();

                var json = File.ReadAllText(SettingsFilePath);
                return JsonSerializer.Deserialize<PluginSettingsData>(json) ?? new PluginSettingsData();
            }
            catch
            {
                return new PluginSettingsData();
            }
        }

        /// <summary>
        /// Сохраняет настройки в файл
        /// </summary>
        public static void SaveSettings(PluginSettingsData settings)
        {
            try
            {
                if (!Directory.Exists(SettingsDirectory))
                    Directory.CreateDirectory(SettingsDirectory);

                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFilePath, json);
            }
            catch
            {
                // Игнорируем ошибки сохранения
            }
        }

        #endregion
    }

    /// <summary>
    /// Данные настроек плагина
    /// </summary>
    public class PluginSettingsData
    {
        /// <summary>
        /// Путь к файлу общих параметров
        /// </summary>
        public string SharedParametersFilePath { get; set; } = string.Empty;
    }
}
