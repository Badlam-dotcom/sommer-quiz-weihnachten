public class QuizQuestion
{
    public int Id { get; set; }
    public string Question { get; set; } = "";
    public List<string> Options { get; set; } = new();
    public int CorrectAnswer { get; set; }
}

public class QuizResult
{
    public string PlayerName { get; set; } = "";
    public int Score { get; set; }
    public DateTime CompletedAt { get; set; }
    public List<UserAnswer> Answers { get; set; } = new();
}

public class UserAnswer
{
    public int QuestionId { get; set; }
    public int SelectedAnswer { get; set; }
    public bool IsCorrect { get; set; }
}

public class QuizViewModel
{
    public QuizQuestion? CurrentQuestion { get; set; }
    public int CurrentQuestionIndex { get; set; }
    public int TotalQuestions { get; set; }
    public string PlayerName { get; set; } = "";
    public int Score { get; set; }
    public List<UserAnswer> Answers { get; set; } = new();
}