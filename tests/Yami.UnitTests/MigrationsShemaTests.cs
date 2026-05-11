using Json.Schema;
using System.Text.Json;
using YamlDotNet.Serialization;

[TestFixture]
public class MigrationSchemaTests
{
    private JsonSchema _yamiMigrationSchema;
    private IDeserializer _yamlDeserializer;

    [OneTimeSetUp]
    public void Setup()
    {
        _yamiMigrationSchema = JsonSchema.FromText(Yami.Resources.YamiMigrationSchema);
        _yamlDeserializer = new DeserializerBuilder().Build();
    }

    [Test, Description("Валидация по JSON-схеме всех файлов миграций из папки migrations")]
    public void ValidateMigrationFiles()
    {
        var migrationsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "migrations");
        // Ищем все *.migr.yaml файлы
        var files = Directory.EnumerateFiles(migrationsPath, "*.migr.yaml", SearchOption.AllDirectories);
        if (!files.Any())
            Assert.Warn("Файлы миграций не найдены.");
        int count = 0;
        foreach (var file in files)
        {
            var yamlContent = File.ReadAllText(file);

            // 1. Конвертируем YAML в объект (Dictionary/List), чтобы проверить структуру
            var yamlObject = _yamlDeserializer.Deserialize<object>(yamlContent);

            // 2. Преобразуем в JsonElement для валидации схемой
            var jsonString = JsonSerializer.Serialize(yamlObject);
            using var jsonDoc = JsonDocument.Parse(jsonString);

            // 3. Валидация
            var result = _yamiMigrationSchema.Evaluate(jsonDoc.RootElement, new EvaluationOptions
            {
                OutputFormat = OutputFormat.Hierarchical
            });

            Assert.IsTrue(result.IsValid, $"Файл {Path.GetFileName(file)} не соответствует схеме: {result.Details}");
            count++;
        }

        Assert.Pass("Успешно проверено миграций: {0}", count);
    }
   
}
