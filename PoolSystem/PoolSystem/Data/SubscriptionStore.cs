using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PoolSystem.Exceptions;
using PoolSystem.Models;

namespace PoolSystem.Data
{
    /// <summary>
    /// Класс «Менеджер абонементных карточек» — хранит список карточек
    /// в отдельном файле (subscriptions.json), не изменяя базовый класс
    /// данных AppData. Обеспечивает добавление, удаление, отметку посещения,
    /// поиск и сортировку карточек.
    /// </summary>
    public static class SubscriptionStore
    {
        /// <summary>Имя файла хранения абонементных карточек.</summary>
        public const string FileName = "subscriptions.json";

        /// <summary>Состояния карточек, предлагаемые в фильтре поиска.</summary>
        public const string AnyStatus = "Все карточки";
        public const string ActiveStatus = "Активные";
        public const string ExhaustedStatus = "Исчерпанные";
        public const string ExpiredStatus = "Истекшие";

        private static List<SubscriptionCard> _cards = new List<SubscriptionCard>();
        private static string _currentPath;

        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        /// <summary>Список абонементных карточек в памяти.</summary>
        public static List<SubscriptionCard> Cards
        {
            get { return _cards; }
        }

        /// <summary>Полный путь файла хранения карточек.</summary>
        public static string CurrentPath
        {
            get { return _currentPath; }
        }

        /// <summary>
        /// Инициализация хранилища при старте приложения:
        /// если файл существует — загружается, иначе создается с демонстрационными данными.
        /// </summary>
        public static void Initialize()
        {
            _currentPath = Path.Combine(AppContext.BaseDirectory, FileName);

            if (File.Exists(_currentPath))
            {
                Load(_currentPath);
            }
            else
            {
                _cards = CreateDemoCards();
                SaveTo(_currentPath);
            }
        }

        /// <summary>Загрузка карточек из указанного файла.</summary>
        /// <param name="path">Полный путь файла.</param>
        /// <exception cref="PoolDataException">Файл отсутствует или поврежден.</exception>
        public static void Load(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    throw new PoolDataException("Файл карточек не найден: " + path);
                }

                string json = File.ReadAllText(path);
                List<SubscriptionCard> loaded = JsonSerializer.Deserialize<List<SubscriptionCard>>(json, SerializerOptions);
                _cards = loaded ?? new List<SubscriptionCard>();
                _currentPath = path;
            }
            catch (JsonException ex)
            {
                throw new PoolDataException("Файл карточек поврежден (нарушена структура JSON).", ex);
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Не удалось прочитать файл карточек.", ex);
            }
        }

        /// <summary>Сохранение карточек в текущий файл.</summary>
        public static void Save()
        {
            if (_currentPath != null)
            {
                SaveTo(_currentPath);
            }
        }

        /// <summary>Сохранение карточек в указанный файл.</summary>
        /// <param name="path">Полный путь файла.</param>
        public static void SaveTo(string path)
        {
            try
            {
                string json = JsonSerializer.Serialize(_cards, SerializerOptions);
                File.WriteAllText(path, json);
                _currentPath = path;
            }
            catch (IOException ex)
            {
                throw new PoolDataException("Не удалось сохранить файл карточек.", ex);
            }
        }

        /// <summary>
        /// Оформляет новую абонементную карточку и сохраняет хранилище.
        /// </summary>
        /// <param name="clientFullName">ФИО клиента.</param>
        /// <param name="serviceName">Название услуги.</param>
        /// <param name="visitsTotal">Количество посещений (0 — безлимит).</param>
        /// <param name="validDays">Срок действия в днях.</param>
        /// <param name="cost">Стоимость карточки, руб.</param>
        /// <returns>Созданная карточка.</returns>
        public static SubscriptionCard Add(string clientFullName, string serviceName,
                                           int visitsTotal, int validDays, decimal cost)
        {
            SubscriptionCard card = new SubscriptionCard(
                GetNextId(), clientFullName, serviceName, visitsTotal, validDays, cost);
            _cards.Add(card);
            Save();
            return card;
        }

        /// <summary>Удаляет карточку по номеру и сохраняет хранилище.</summary>
        /// <param name="id">Номер удаляемой карточки.</param>
        public static void Remove(int id)
        {
            SubscriptionCard card = FindById(id);
            _cards.Remove(card);
            Save();
        }

        /// <summary>Отмечает посещение по карточке и сохраняет хранилище.</summary>
        /// <param name="id">Номер карточки.</param>
        /// <exception cref="InvalidOperationException">Карточка истекла или исчерпана.</exception>
        public static void UseVisit(int id)
        {
            SubscriptionCard card = FindById(id);
            card.UseVisit();
            Save();
        }

        /// <summary>Возвращает карточку по номеру или бросает исключение.</summary>
        /// <param name="id">Номер карточки.</param>
        public static SubscriptionCard FindById(int id)
        {
            SubscriptionCard card = _cards.FirstOrDefault(c => c.Id == id);
            if (card == null)
            {
                throw new PoolDataException("Абонементная карточка №" + id + " не найдена.");
            }
            return card;
        }

        /// <summary>
        /// Поиск карточек: по части ФИО клиента и состоянию карточки.
        /// </summary>
        /// <param name="clients">Исходный список карточек.</param>
        /// <param name="clientPattern">Часть ФИО клиента (пусто — не учитывается).</param>
        /// <param name="status">Состояние карточки из списка фильтров.</param>
        public static List<SubscriptionCard> Search(List<SubscriptionCard> clients,
                                                    string clientPattern, string status)
        {
            IEnumerable<SubscriptionCard> query = clients ?? new List<SubscriptionCard>();

            if (!string.IsNullOrWhiteSpace(clientPattern))
            {
                string pattern = clientPattern.Trim().ToLowerInvariant();
                query = query.Where(c => c.ClientFullName.ToLowerInvariant().Contains(pattern));
            }

            switch (status)
            {
                case ActiveStatus:
                    query = query.Where(c => c.IsActive);
                    break;
                case ExhaustedStatus:
                    query = query.Where(c => c.IsExhausted && !c.IsExpired);
                    break;
                case ExpiredStatus:
                    query = query.Where(c => c.IsExpired);
                    break;
            }

            return query.ToList();
        }

        /// <summary>Сортировка карточек по дате оформления (сначала новые).</summary>
        public static List<SubscriptionCard> SortByPurchaseDate(List<SubscriptionCard> clients)
        {
            return (clients ?? new List<SubscriptionCard>())
                   .OrderByDescending(c => c.PurchaseDate)
                   .ThenBy(c => c.Id)
                   .ToList();
        }

        /// <summary>Сортировка карточек по остатку посещений (сначала заканчивающиеся).</summary>
        public static List<SubscriptionCard> SortByRemainingVisits(List<SubscriptionCard> clients)
        {
            return (clients ?? new List<SubscriptionCard>())
                   .OrderBy(c => c.RemainingVisits == -1 ? int.MaxValue : c.RemainingVisits)
                   .ThenBy(c => c.ClientFullName)
                   .ToList();
        }

        /// <summary>Сортировка карточек по ФИО клиента (по алфавиту).</summary>
        public static List<SubscriptionCard> SortByClient(List<SubscriptionCard> clients)
        {
            return (clients ?? new List<SubscriptionCard>())
                   .OrderBy(c => c.ClientFullName)
                   .ThenBy(c => c.Id)
                   .ToList();
        }

        /// <summary>Сбрасывает хранилище к демонстрационному набору данных.</summary>
        public static void ResetToDemo()
        {
            _cards = CreateDemoCards();
            Save();
        }

        /// <summary>Возвращает следующий свободный номер карточки.</summary>
        private static int GetNextId()
        {
            return _cards.Count == 0 ? 1 : _cards.Max(c => c.Id) + 1;
        }

        /// <summary>
        /// Создает демонстрационный набор карточек с разными состояниями
        /// (активные, исчерпанные, истекшие, безлимитные).
        /// </summary>
        private static List<SubscriptionCard> CreateDemoCards()
        {
            List<SubscriptionCard> cards = new List<SubscriptionCard>();

            cards.Add(new SubscriptionCard(1, "Иванов Иван Иванович", "Абонемент на 8 посещений", 8, 30, 56.00m));
            cards.Add(new SubscriptionCard(2, "Петрова Мария Сергеевна", "Безлимитный абонемент (месяц)", 0, 30, 120.00m));

            SubscriptionCard exhausted = new SubscriptionCard(3, "Сидоров Алексей Павлович", "Абонемент на 4 посещений", 4, 21, 32.00m);
            exhausted.VisitsUsed = 4;
            exhausted.PurchaseDate = DateTime.Today.AddDays(-20);
            exhausted.ValidUntil = DateTime.Today.AddDays(1);
            cards.Add(exhausted);

            SubscriptionCard expired = new SubscriptionCard(4, "Козловская Ольга Николаевна", "Абонемент на 8 посещений", 8, 14, 56.00m);
            expired.PurchaseDate = DateTime.Today.AddDays(-30);
            expired.ValidUntil = DateTime.Today.AddDays(-16);
            cards.Add(expired);

            cards.Add(new SubscriptionCard(5, "Иванов Иван Иванович", "Безлимитный абонемент (месяц)", 0, 60, 220.00m));

            return cards;
        }
    }
}
