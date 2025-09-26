using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

[Route("")]
public class QuizController : Controller
{
    private readonly QuizService _quizService;

    public QuizController(QuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("start")]
    public IActionResult Start(string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
        {
            ViewBag.Error = "Bitte geben Sie Ihren Namen ein.";
            return View("Index");
        }

        // Quiz-Daten in Session speichern
        HttpContext.Session.SetString("PlayerName", playerName);
        HttpContext.Session.SetInt32("CurrentQuestion", 0);
        HttpContext.Session.SetInt32("Score", 0);
        HttpContext.Session.SetString("Answers", "[]");

        return RedirectToAction("Question");
    }

    [HttpGet("question")]
    public IActionResult Question()
    {
        var currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
        var playerName = HttpContext.Session.GetString("PlayerName");

        if (string.IsNullOrEmpty(playerName))
            return RedirectToAction("Index");

        var question = _quizService.GetQuestion(currentIndex);
        if (question == null)
            return RedirectToAction("Results");

        var viewModel = new QuizViewModel
        {
            CurrentQuestion = question,
            CurrentQuestionIndex = currentIndex + 1,
            TotalQuestions = _quizService.GetTotalQuestions(),
            PlayerName = playerName,
            Score = HttpContext.Session.GetInt32("Score") ?? 0
        };

        return View(viewModel);
    }

    [HttpPost("answer")]
    public async Task<IActionResult> SubmitAnswer(int selectedAnswer)
    {
        var currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
        var score = HttpContext.Session.GetInt32("Score") ?? 0;
        var answersJson = HttpContext.Session.GetString("Answers") ?? "[]";
        var answers = JsonSerializer.Deserialize<List<UserAnswer>>(answersJson) ?? new List<UserAnswer>();

        var question = _quizService.GetQuestion(currentIndex);
        if (question != null)
        {
            var isCorrect = selectedAnswer == question.CorrectAnswer;
            if (isCorrect) score++;

            answers.Add(new UserAnswer
            {
                QuestionId = question.Id,
                SelectedAnswer = selectedAnswer,
                IsCorrect = isCorrect
            });

            HttpContext.Session.SetInt32("Score", score);
            HttpContext.Session.SetString("Answers", JsonSerializer.Serialize(answers));
        }

        HttpContext.Session.SetInt32("CurrentQuestion", currentIndex + 1);

        return RedirectToAction("Question");
    }

    [HttpGet("results")]
    public async Task<IActionResult> Results()
    {
        var playerName = HttpContext.Session.GetString("PlayerName");
        var score = HttpContext.Session.GetInt32("Score") ?? 0;
        var answersJson = HttpContext.Session.GetString("Answers") ?? "[]";
        var answers = JsonSerializer.Deserialize<List<UserAnswer>>(answersJson) ?? new List<UserAnswer>();

        if (string.IsNullOrEmpty(playerName))
            return RedirectToAction("Index");

        var result = new QuizResult
        {
            PlayerName = playerName,
            Score = score,
            CompletedAt = DateTime.Now,
            Answers = answers
        };

        await _quizService.SaveResultAsync(result);

        var viewModel = new QuizViewModel
        {
            PlayerName = playerName,
            Score = score,
            TotalQuestions = _quizService.GetTotalQuestions(),
            Answers = answers
        };

        // Session löschen
        HttpContext.Session.Clear();

        return View(viewModel);
    }

    [HttpGet("admin")]
    public async Task<IActionResult> Admin()
    {
        var results = await _quizService.LoadResultsAsync();
        return View(results.OrderByDescending(r => r.Score).ThenBy(r => r.CompletedAt).ToList());
    }
}