using System;
using System.Collections.Generic;
using System.IO;
using MagicEntry.Plugins.SheduleParams.Models;

namespace MagicEntry.Plugins.SheduleParams.Services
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

    /// <summary>
    /// Класс для работы с файлами общих параметров Revit
    /// </summary>
    public class SharedParametersFileReader
    {
        #region Fields

        private readonly string _filePath;
        private SharedParametersFile _parametersFile;

        #endregion

        #region Constructors

        /// <summary>
        /// Инициализирует читатель файла общих параметров
        /// </summary>
        public SharedParametersFileReader(string filePath)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
            LoadParametersFile();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Читает файл общих параметров и возвращает словарь имя->GUID
        /// </summary>
        public Dictionary<string, string> ReadSharedParameters(string filePath)
        {
            var parameters = new Dictionary<string, string>();

            try
            {
                var tempFile = new SharedParametersFile(filePath);
                foreach (var param in tempFile.AllParameters)
                {
                    parameters[param.Name] = param.GUID;
                }
            }
            catch
            {
                // Возвращаем пустой словарь в случае ошибки
            }

            return parameters;
        }

        /// <summary>
        /// Находит GUID параметра по его имени в файле общих параметров
        /// </summary>
        public string FindParameterByName(string filePath, string parameterName)
        {
            try
            {
                var tempFile = new SharedParametersFile(filePath);
                var parameter = tempFile.FindParameterByName(parameterName);
                return parameter?.GUID;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Находит информацию о параметре по его имени в сохраненном файле
        /// </summary>
        public SharedParameterInfo FindParameterByName(string parameterName)
        {
            try
            {
                if (_parametersFile == null)
                    LoadParametersFile();

                var modelParam = _parametersFile?.FindParameterByName(parameterName);
                if (modelParam != null)
                {
                    return new SharedParameterInfo
                    {
                        GUID = modelParam.GUID,
                        Name = modelParam.Name,
                        Group = modelParam.Group,
                        DataType = modelParam.DataType,
                        DataCategory = modelParam.DataCategory
                    };
                }
            }
            catch (Exception)
            {
                // Return null on any error
            }

            return null;
        }

        /// <summary>
        /// Перезагружает файл параметров
        /// </summary>
        public void ReloadFile()
        {
            LoadParametersFile();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Загружает файл параметров в модель
        /// </summary>
        private void LoadParametersFile()
        {
            try
            {
                if (!string.IsNullOrEmpty(_filePath) && File.Exists(_filePath))
                {
                    _parametersFile = new SharedParametersFile(_filePath);
                }
            }
            catch
            {
                _parametersFile = null;
            }
        }

        #endregion
    }
}
