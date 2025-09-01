using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace MagicEntry.Plugins.SheduleParams.Services
{
    /// <summary>
    /// Класс для работы с файлами общих параметров Revit
    /// </summary>
    public static class SharedParametersFileReader
    {
        #region Public Methods

        /// <summary>
        /// Читает файл общих параметров и возвращает словарь имя->GUID
        /// </summary>
        public static Dictionary<string, string> ReadSharedParameters(string filePath)
        {
            var parameters = new Dictionary<string, string>();

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return parameters;

            try
            {
                var lines = File.ReadAllLines(filePath);
                bool inParamsSection = false;

                foreach (var line in lines)
                {
                    var trimmedLine = line.Trim();

                    // Начало секции параметров
                    if (trimmedLine.StartsWith("*PARAM"))
                    {
                        inParamsSection = true;
                        continue;
                    }

                    // Конец секции или начало новой секции
                    if (trimmedLine.StartsWith("*") && !trimmedLine.StartsWith("*PARAM"))
                    {
                        inParamsSection = false;
                        continue;
                    }

                    // Обработка строки параметра
                    if (inParamsSection && !string.IsNullOrEmpty(trimmedLine))
                    {
                        var paramInfo = ParseParameterLine(trimmedLine);
                        if (paramInfo.HasValue)
                        {
                            parameters[paramInfo.Value.Name] = paramInfo.Value.Guid;
                        }
                    }
                }
            }
            catch
            {
                // Возвращаем пустой словарь в случае ошибки
            }

            return parameters;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Парсит строку параметра из файла общих параметров
        /// Формат: GUID	NAME	DATATYPE	DATACATEGORY	GROUP	VISIBLE	DESCRIPTION	USERMODIFIABLE
        /// </summary>
        private static (string Guid, string Name)? ParseParameterLine(string line)
        {
            try
            {
                var parts = line.Split('\t');
                if (parts.Length >= 2)
                {
                    var guid = parts[0].Trim();
                    var name = parts[1].Trim();

                    // Проверяем, что GUID имеет правильный формат
                    if (IsValidGuid(guid) && !string.IsNullOrEmpty(name))
                    {
                        return (guid, name);
                    }
                }
            }
            catch
            {
                // Игнорируем ошибки парсинга отдельных строк
            }

            return null;
        }

        /// <summary>
        /// Проверяет, является ли строка валидным GUID
        /// </summary>
        private static bool IsValidGuid(string guidString)
        {
            return Guid.TryParse(guidString, out _);
        }

        #endregion
    }
}
