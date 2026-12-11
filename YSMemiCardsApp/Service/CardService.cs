using Dapper;
using Microsoft.Data.Sqlite;
using Serilog;
using System.Windows;
using YSMemiCardsApp.Data;

namespace YSMemiCardsApp.Service
{
    internal class CardService
    {
        private readonly ILogger log;
        private SqliteConnection Connection { get; init; } = ConnectionService.Instance.Connection;

        public CardService(ILogger logger)
        {
            this.log = logger.ForContext<CardService>();

            try
            {
                using var command = Connection.CreateCommand();
                command.CommandText = """
                CREATE TABLE IF NOT EXISTS cards (
                    id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    word TEXT NOT NULL UNIQUE,
                    translations TEXT NOT NULL,
                    createdAt DATETIME,
                    lastTimeUsed DATETIME,
                    level INTEGER
                    );  
                """;
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error creating products table");
                throw;
            }
        }

        public async Task<string?> AddAsync(Card card)
        {
            // Id в SQL не передаем — SQLite сгенерирует его автоматически и вернет через RETURNING
            const string sql = """
                    INSERT INTO cards (word, translations, createdAt, lastTimeUsed, level)
                    VALUES (@Word, @Translations, @CreatedAt, @LastTimeUsed, @Level)
                    RETURNING Id;
                    """;

            try
            {
                int newId = await Connection.ExecuteScalarAsync<int>(sql, card);
                card?.Id = newId; // сразу записываем сгенерированный Id в объект
                return null;
            }
            catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067) // SQLITE_CONSTRAINT_UNIQUE
            {
                // Нарушение уникальности (например, дубликат Word или ID)
                return "Такое слово уже есть в словаре.";
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error adding new card with word {CardWord}", card.Word);
                return ex.Message; // Возвращаем сообщение об ошибке, чтобы его можно было показать пользователю
            }
        }

        public async Task DeleteAsync(Card card)
        {
            using var command = Connection.CreateCommand();
            command.CommandText = "DELETE FROM cards WHERE Id = @Id";
            await Connection.ExecuteAsync(command.CommandText, new { card.Id });
        }

        public async Task<IEnumerable<Card>> GetCardsAsync()
        {
            try
            {
                const string sql = """
                    SELECT id, word, translations, createdAt, lastTimeUsed, level
                    FROM cards
                    ORDER BY word;
                    """;

                // QueryAsync автоматически мапит каждую строку в экземпляр Card, используя имена столбцов и свойства класса
                IEnumerable<Card> items = await Connection.QueryAsync<Card>(sql);

                return items.AsList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while fetching products from database");
                throw;
            }
        }

        public async Task<string?> UpdateAsync(Card card)
        {
            try
            {
                const string sql = """
                    UPDATE cards
                    SET word = @Word,
                        translations = @Translations,
                        createdAt = @CreatedAt,
                        lastTimeUsed = @LastTimeUsed,
                        level = @Level
                    WHERE id = @Id;
                    """;
                var result = await Connection.ExecuteAsync(sql, card);
                if (result == 0)
                {
                    return $"No card found with Id {card.Id} to update.";
                }

                return null; // Возвращаем null, если обновление прошло успешно
            }
            catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067) // SQLITE_CONSTRAINT_UNIQUE
            {
                // Нарушение уникальности (например, дубликат Word или ID)
                return "Такое слово уже есть в словаре.";
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error updating card with Id {CardId}", card.Id);
                return ex.Message;
            }
        }
    }
}
