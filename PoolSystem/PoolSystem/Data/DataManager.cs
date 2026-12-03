using System;
using System.IO;
using System.Text.Json;
using PoolSystem.Exceptions;

namespace PoolSystem.Data
{
    /// <summary>
    /// Класс «Менеджер данных» — обеспечивает весь обмен данными с файлом:
    /// инициализацию, загрузку, сохранение, создание и удаление файла.
    /// Данные хранятся в памяти один раз (поле _data), повторные обращения
    /// к файлу при работе с записями не выполняются.
    /// </summary>
    public static class DataManager
    {
        /// <summary>Имя файла данных, создаваемого при первом запуске приложения.</summary>
        public const string DefaultFileName = "pool_data.json";

        private static AppData _data;
        private static string _currentPath;

        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        /// <summary>Текущие данные приложения (списки клиентов, услуг, продаж, расходов).</summary>
        public static AppData Data
        {
            get { return _data; }
        }

        /// <summary>Полный путь текущего файла данных (null — файл еще не выбран).</summary>
        public static string CurrentPath
        {
            get { return _currentPath; }
        }

        /// <summary>
        /// Инициализация данных при старте приложения:
        /// если файл существует — загружается, иначе создается с демонстрационными данными.
        /// </summary>
        public static void Initialize()
        {
            _currentPath = GetDefaultPath();

            if (File.Exists(_currentPath))
            {
                Load(_currentPath);
            }
            else
            {
                _data = DemoData.Create();
                SaveTo(_currentPath);
            }
        }

        /// <summary>
        /// Сброс данных к демонстрационному набору (резервный случай при повреждении файла).
        /// </summary>
        public static void ResetToDemoData()
        {
            _data = DemoData.Create();
            _currentPath = GetDefaultPath();
            SaveTo(_currentPath);
        }

        /// <summary>
        /// Загрузка данных из указанного файла.
        /// </summary>
        /// <param name="path">Полный путь к файлу данных.</param>
        /// <exception cref="PoolDataException">Файл не найден, недоступен или поврежден.</exception>
        public static void Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new PoolDataException("Файл данных не найден: " + path);
            }

            try
            {
                string json = File.ReadAllText(path);
                AppData loaded = JsonSerializer.Deserialize<AppData>(json, SerializerOptions);

                if (loaded == null)
                {
                    throw new PoolDataException("Файл данных пуст или имеет недопустимый формат.");
                }

                _data = loaded;
                _currentPath = path;
            }
            catch (JsonException ex)
            {
                throw new PoolDataException("Файл данных поврежден (ошибка формата JSON).", ex);
            }
            catch (ArgumentException ex)
            {
                throw new PoolDataException("Содержимое файла данных некорректно: " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Ошибка чтения файла данных.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new PoolDataException("Нет прав доступа к файлу данных.", ex);
            }
        }

        /// <summary>
        /// Сохранение данных в текущий файл.
        /// </summary>
        /// <exception cref="PoolDataException">Файл не выбран или ошибка записи.</exception>
        public static void Save()
        {
            if (string.IsNullOrEmpty(_currentPath))
            {
                throw new PoolDataException("Файл данных не выбран. Создайте новый или откройте существующий файл.");
            }

            SaveTo(_currentPath);
        }

        /// <summary>
        /// Сохранение данных в указанный файл.
        /// </summary>
        /// <param name="path">Полный путь к файлу данных.</param>
        /// <exception cref="PoolDataException">Ошибка записи на диск.</exception>
        public static void SaveTo(string path)
        {
            try
            {
                string json = JsonSerializer.Serialize(_data, SerializerOptions);
                File.WriteAllText(path, json);
                _currentPath = path;
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Ошибка записи файла данных.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new PoolDataException("Нет прав доступа к файлу данных.", ex);
            }
        }

        /// <summary>
        /// Создание нового (пустого) файла данных с перезаписью текущего.
        /// </summary>
        public static void CreateNewFile()
        {
            string path = string.IsNullOrEmpty(_currentPath) ? GetDefaultPath() : _currentPath;
            _data = new AppData();
            SaveTo(path);
        }

        /// <summary>
        /// Удаление файла данных. После удаления в памяти создается пустой набор данных.
        /// </summary>
        /// <exception cref="PoolDataException">Файл не существует или ошибка удаления.</exception>
        public static void DeleteFile()
        {
            if (string.IsNullOrEmpty(_currentPath) || !File.Exists(_currentPath))
            {
                throw new PoolDataException("Файл данных не существует — удалять нечего.");
            }

            try
            {
                File.Delete(_currentPath);
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Ошибка удаления файла данных.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new PoolDataException("Нет прав на удаление файла данных.", ex);
            }

            _data = new AppData();
            _currentPath = GetDefaultPath();
        }

        /// <summary>Возвращает путь файла данных по умолчанию (в каталоге приложения).</summary>
        private static string GetDefaultPath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DefaultFileName);
        }
    }
}
