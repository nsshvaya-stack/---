using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using PoolSystem.Exceptions;

namespace PoolSystem.Data
{
    /// <summary>
    /// Класс «Менеджер резервных копий» — создает и восстанавливает копии
    /// всех файлов данных приложения в папке backups. Копии именованы
    /// датой и временем с пометкой причины создания, поэтому удобно
    /// сортируются и легко находятся. Старые копии автоматически удаляются
    /// (хранится не более <see cref="KeepCount"/> последних копий).
    /// </summary>
    public static class BackupManager
    {
        /// <summary>Имя папки резервных копий (в каталоге приложения).</summary>
        public const string BackupsFolderName = "backups";

        /// <summary>Количество хранимых резервных копий (старые удаляются).</summary>
        public const int KeepCount = 10;

        /// <summary>Файлы данных, копируемые в резервную копию.</summary>
        private static readonly string[] DataFileNames =
        {
            DataManager.DefaultFileName,
            SubscriptionStore.FileName,
            ScheduleStore.FileName
        };

        /// <summary>Полный путь папки резервных копий.</summary>
        public static string BackupsFolder
        {
            get { return Path.Combine(AppContext.BaseDirectory, BackupsFolderName); }
        }

        /// <summary>
        /// Создает резервную копию всех существующих файлов данных.
        /// </summary>
        /// <param name="reason">Причина создания копии (для имени папки).</param>
        /// <returns>Полный путь созданной папки копии.</returns>
        /// <exception cref="PoolDataException">Не удалось создать копию.</exception>
        public static string CreateBackup(string reason)
        {
            try
            {
                Directory.CreateDirectory(BackupsFolder);

                string folderName = DateTime.Now.ToString("yyyy-MM-dd_HHmmss") +
                                    "_" + Sanitize(reason);
                string folderPath = Path.Combine(BackupsFolder, folderName);
                Directory.CreateDirectory(folderPath);

                int copiedCount = 0;
                foreach (string fileName in DataFileNames)
                {
                    string sourcePath = Path.Combine(AppContext.BaseDirectory, fileName);
                    if (File.Exists(sourcePath))
                    {
                        File.Copy(sourcePath, Path.Combine(folderPath, fileName), true);
                        copiedCount++;
                    }
                }

                if (copiedCount == 0)
                {
                    Directory.Delete(folderPath, true);
                    throw new PoolDataException("Нет файлов данных для создания резервной копии.");
                }

                PruneOldBackups();
                return folderPath;
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Не удалось создать резервную копию.", ex);
            }
        }

        /// <summary>
        /// Возвращает список папок резервных копий (от новых к старым).
        /// </summary>
        public static List<string> ListBackups()
        {
            if (!Directory.Exists(BackupsFolder))
            {
                return new List<string>();
            }

            return Directory.GetDirectories(BackupsFolder)
                            .OrderByDescending(path => Path.GetFileName(path))
                            .ToList();
        }

        /// <summary>
        /// Восстанавливает файлы данных из указанной резервной копии
        /// (перезаписывает текущие файлы в каталоге приложения).
        /// </summary>
        /// <param name="backupPath">Полный путь папки резервной копии.</param>
        /// <exception cref="PoolDataException">Копия пуста или недоступна.</exception>
        public static void Restore(string backupPath)
        {
            try
            {
                if (!Directory.Exists(backupPath))
                {
                    throw new PoolDataException("Папка резервной копии не найдена: " + backupPath);
                }

                string[] files = Directory.GetFiles(backupPath, "*.json");
                if (files.Length == 0)
                {
                    throw new PoolDataException("В папке резервной копии нет файлов данных.");
                }

                foreach (string file in files)
                {
                    string targetPath = Path.Combine(AppContext.BaseDirectory, Path.GetFileName(file));
                    File.Copy(file, targetPath, true);
                }
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Не удалось восстановить данные из копии.", ex);
            }
        }

        /// <summary>Удаляет наиболее старые копии с превышением лимита <see cref="KeepCount"/>.</summary>
        private static void PruneOldBackups()
        {
            List<string> backups = ListBackups();
            for (int i = KeepCount; i < backups.Count; i++)
            {
                try
                {
                    Directory.Delete(backups[i], true);
                }
                catch (IOException)
                {
                    // неудаленная старая копия не критична: работа приложения не прерывается
                }
            }
        }

        /// <summary>Приводит причину создания копии к безопасному имени папки.</summary>
        private static string Sanitize(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                return "backup";
            }

            StringBuilder builder = new StringBuilder();
            foreach (char symbol in reason.Trim())
            {
                builder.Append(Path.GetInvalidFileNameChars().Contains(symbol) ? '_' : symbol);
            }
            return builder.ToString();
        }
    }
}
