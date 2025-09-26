using System.Text.Json;

public class QuizService
{
    private readonly List<QuizQuestion> _questions;
    private readonly string _resultsFilePath = "quiz_results.json";

    public QuizService()
    {
        _questions = InitializeQuestions();
    }

    private List<QuizQuestion> InitializeQuestions()
    {
        return new List<QuizQuestion>
        {
            new QuizQuestion
            {
                Id = 1,
                Question = "In welchem Jahr wurde SOMMER gegründet?",
                Options = new List<string> { "1975", "1980", "1985", "1990" },
                CorrectAnswer = 1
            },
            new QuizQuestion
            {
                Id = 2,
                Question = "Wo hat SOMMER seinen Hauptsitz?",
                Options = new List<string> { "Stuttgart", "München", "Kirchheim unter Teck", "Frankfurt" },
                CorrectAnswer = 2
            },
            new QuizQuestion
            {
                Id = 3,
                Question = "Seit wann ist SOMMER nach DIN EN ISO 9001 zertifiziert?",
                Options = new List<string> { "1990", "1995", "2000", "2005" },
                CorrectAnswer = 1
            },
            new QuizQuestion
            {
                Id = 4,
                Question = "Wie viele Patente hat SOMMER angemeldet?",
                Options = new List<string> { "45", "58", "68", "78" },
                CorrectAnswer = 2
            },
            new QuizQuestion
            {
                Id = 5,
                Question = "Was macht SOMMER Garagentorantriebe besonders laufruhig?",
                Options = new List<string> { "Riemenantrieb", "Mitlaufender Motor", "Kettenantrieb", "Hydraulik" },
                CorrectAnswer = 1
            },
            new QuizQuestion
            {
                Id = 6,
                Question = "Über welchen Kanal vertreibt SOMMER seine Produkte?",
                Options = new List<string> { "Online-Shop", "Fachhandel", "Supermärkte", "Direktvertrieb" },
                CorrectAnswer = 1
            },
            new QuizQuestion
            {
                Id = 7,
                Question = "Was ist ein Hauptmerkmal von SOMMER Garagentorantrieben?",
                Options = new List<string> { "Hohe Wartungskosten", "Wartungsfrei", "Monatliche Wartung", "Wöchentliche Wartung" },
                CorrectAnswer = 1
            },
            new QuizQuestion
            {
                Id = 8,
                Question = "Welche Bereiche gehören NICHT zu SOMMER's Produktpalette?",
                Options = new List<string> { "Garagentorantriebe", "Fensterantriebe", "Drehtorantriebe", "Smart Home Lösungen" },
                CorrectAnswer = 1
            }
        };
    }

    public List<QuizQuestion> GetQuestions() => _questions;
    public QuizQuestion? GetQuestion(int index) => index < _questions.Count ? _questions[index] : null;
    public int GetTotalQuestions() => _questions.Count;

    public async Task SaveResultAsync(QuizResult result)
    {
        try
        {
            var results = await LoadResultsAsync();
            results.Add(result);

            var json = JsonSerializer.Serialize(results, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            await File.WriteAllTextAsync(_resultsFilePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fehler beim Speichern der Ergebnisse: {ex.Message}");
        }
    }

    public async Task<List<QuizResult>> LoadResultsAsync()
    {
        try
        {
            if (!File.Exists(_resultsFilePath))
                return new List<QuizResult>();

            var json = await File.ReadAllTextAsync(_resultsFilePath);
            return JsonSerializer.Deserialize<List<QuizResult>>(json) ?? new List<QuizResult>();
        }
        catch
        {
            return new List<QuizResult>();
        }
    }
}