using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MagicEntry.Plugins.SheduleParams.Models
{
    /// <summary>
    /// Модель группы параметров из файла общих параметров
    /// </summary>
    public class SharedParameterGroup
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<SharedParameterInfo> Parameters { get; set; } = new List<SharedParameterInfo>();
    }

    /// <summary>
    /// Модель файла общих параметров Revit
    /// </summary>
    public class SharedParametersFile
    {
        #region Properties

        public string FilePath { get; private set; } = string.Empty;
        public List<SharedParameterGroup> Groups { get; private set; } = new List<SharedParameterGroup>();
        public List<SharedParameterInfo> AllParameters => Groups.SelectMany(g => g.Parameters).ToList();

        #endregion

        #region Constructors

        /// <summary>
        /// Создает модель файла общих параметров
        /// </summary>
        public SharedParametersFile(string filePath)
        {
            FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            ParseFile();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Находит параметр по имени
        /// </summary>
        public SharedParameterInfo FindParameterByName(string parameterName)
        {
            if (string.IsNullOrEmpty(parameterName))
                return null;

            return AllParameters.FirstOrDefault(p =>
                string.Equals(p.Name?.Trim(), parameterName?.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Находит группу по имени
        /// </summary>
        public SharedParameterGroup FindGroupByName(string groupName)
        {
            if (string.IsNullOrEmpty(groupName))
                return null;

            return Groups.FirstOrDefault(g =>
                string.Equals(g.Name?.Trim(), groupName?.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Перезагружает файл
        /// </summary>
        public void Reload()
        {
            Groups.Clear();
            ParseFile();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Парсит файл общих параметров
        /// </summary>
        private void ParseFile()
        {
            if (string.IsNullOrEmpty(FilePath) || !File.Exists(FilePath))
                return;

            try
            {
                string[] lines = ReadFileWithCorrectEncoding();
                ParseLines(lines);
            }
            catch (Exception)
            {
                // В случае ошибки оставляем пустые коллекции
            }
        }

        /// <summary>
        /// Читает файл с правильной кодировкой для кириллицы
        /// </summary>
        private string[] ReadFileWithCorrectEncoding()
        {
            // Пробуем разные кодировки для корректного чтения кириллицы
            var encodings = new[]
            {
                Encoding.UTF8,
                Encoding.GetEncoding("windows-1251"),
                Encoding.GetEncoding("cp1251"),
                Encoding.Default
            };

            foreach (var encoding in encodings)
            {
                try
                {
                    return File.ReadAllLines(FilePath, encoding);
                }
                catch
                {
                    // Пробуем следующую кодировку
                }
            }

            // Если ничего не сработало, используем UTF8
            return File.ReadAllLines(FilePath, Encoding.UTF8);
        }

        /// <summary>
        /// Парсит строки файла
        /// </summary>
        private void ParseLines(string[] lines)
        {
            var currentGroups = new Dictionary<string, SharedParameterGroup>();
            SharedParameterGroup currentGroup = null;
            bool inParamsSection = false;

            foreach (var line in lines)
            {
                var trimmedLine = line.Trim();

                if (string.IsNullOrEmpty(trimmedLine))
                    continue;

                // Парсинг групп
                if (trimmedLine.StartsWith("*GROUP"))
                {
                    var group = ParseGroupLine(trimmedLine);
                    if (group != null)
                    {
                        currentGroups[group.Id] = group;
                        Groups.Add(group);
                    }
                    continue;
                }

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

                // Парсинг параметров
                if (inParamsSection)
                {
                    var parameter = ParseParameterLine(trimmedLine, currentGroups);
                    if (parameter != null)
                    {
                        // Находим группу для параметра
                        var group = currentGroups.Values.FirstOrDefault(g => g.Name == parameter.Group);
                        if (group != null)
                        {
                            group.Parameters.Add(parameter);
                        }
                        else
                        {
                            // Создаем группу по умолчанию, если не найдена
                            var defaultGroup = Groups.FirstOrDefault(g => g.Name == "Default") ??
                                             new SharedParameterGroup { Id = "0", Name = "Default" };
                            if (!Groups.Contains(defaultGroup))
                                Groups.Add(defaultGroup);

                            parameter.Group = "Default";
                            defaultGroup.Parameters.Add(parameter);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Парсит строку группы
        /// Формат: *GROUP	ID	NAME
        /// </summary>
        private SharedParameterGroup ParseGroupLine(string line)
        {
            try
            {
                var parts = line.Split('\t');
                if (parts.Length >= 3)
                {
                    return new SharedParameterGroup
                    {
                        Id = parts[1].Trim(),
                        Name = parts[2].Trim()
                    };
                }
            }
            catch
            {
                // Игнорируем ошибки парсинга
            }

            return null;
        }

        /// <summary>
        /// Парсит строку параметра
        /// Формат: GUID	NAME	DATATYPE	DATACATEGORY	GROUP	VISIBLE	DESCRIPTION	USERMODIFIABLE
        /// </summary>
        private SharedParameterInfo ParseParameterLine(string line, Dictionary<string, SharedParameterGroup> groups)
        {
            try
            {
                var parts = line.Split('\t');
                if (parts.Length >= 5)
                {
                    var guid = parts[0].Trim();
                    var name = parts[1].Trim();
                    var dataType = parts[2].Trim();
                    var dataCategory = parts[3].Trim();
                    var groupId = parts[4].Trim();

                    if (!string.IsNullOrWhiteSpace(guid) && !string.IsNullOrWhiteSpace(name) && IsValidGuid(guid))
                    {
                        var groupName = groups.TryGetValue(groupId, out var group) ? group.Name : "Default";

                        return new SharedParameterInfo
                        {
                            GUID = guid,
                            Name = name,
                            DataType = dataType,
                            DataCategory = dataCategory,
                            Group = groupName
                        };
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
        /// Проверяет валидность GUID
        /// </summary>
        private bool IsValidGuid(string guidString)
        {
            return Guid.TryParse(guidString, out _);
        }

        #endregion
    }
}
