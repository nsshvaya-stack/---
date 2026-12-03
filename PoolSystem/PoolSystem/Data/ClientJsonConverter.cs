using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using PoolSystem.Models;

namespace PoolSystem.Data
{
    /// <summary>
    /// Свой преобразователь JSON для полиморфного класса <see cref="Client"/>.
    /// При сериализации записываются ФИО и категория клиента,
    /// при десериализации по категории корректно создается объект
    /// нужного класса-наследника (Студент, Сотрудник, Сторонний посетитель),
    /// благодаря чему после перезагрузки приложения не теряются скидки.
    /// </summary>
    public class ClientJsonConverter : JsonConverter<Client>
    {
        /// <summary>
        /// Чтение объекта клиента из JSON.
        /// </summary>
        public override Client Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (JsonDocument document = JsonDocument.ParseValue(ref reader))
            {
                JsonElement root = document.RootElement;

                string fullName = string.Empty;
                string category = string.Empty;

                if (root.TryGetProperty(nameof(Client.FullName), out JsonElement nameElement))
                {
                    fullName = nameElement.GetString() ?? string.Empty;
                }
                if (root.TryGetProperty(nameof(Client.Category), out JsonElement categoryElement))
                {
                    category = categoryElement.GetString() ?? string.Empty;
                }

                switch (category)
                {
                    case StudentClient.CategoryName:
                        return new StudentClient(fullName);
                    case StaffClient.CategoryName:
                        return new StaffClient(fullName);
                    default:
                        return new ExternalClient(fullName);
                }
            }
        }

        /// <summary>
        /// Запись объекта клиента в JSON.
        /// </summary>
        public override void Write(Utf8JsonWriter writer, Client value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString(nameof(Client.FullName), value.FullName);
            writer.WriteString(nameof(Client.Category), value.Category);
            writer.WriteEndObject();
        }
    }
}
