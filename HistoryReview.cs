namespace RussiaHistoryQuiz;

internal sealed record SurveyAnswers(
    string Name,
    string? BattleLeader,
    IReadOnlyList<string> MilitiaLeaders,
    string? FirstEmperor,
    int ReformYear,
    DateTime? FirstFlight,
    int CrewSize,
    bool WantsToLeaveNote,
    string? Note);

internal static class HistoryReview
{
    private static readonly DateTime GagarinFlight = new(1961, 4, 12);
    private static readonly HashSet<string> MilitiaLeaders = ["Кузьма Минин", "Дмитрий Пожарский"];

    public static IReadOnlyList<ReviewItem> Mark(SurveyAnswers answers) =>
    [
        new("Ледовое побоище", answers.BattleLeader,
            answers.BattleLeader == "Александр Невский",
            "Александр Невский возглавлял русское войско в сражении на Чудском озере в 1242 году."),
        new("Второе народное ополчение",
            answers.MilitiaLeaders.Count == 0 ? null : string.Join(", ", answers.MilitiaLeaders),
            MilitiaLeaders.SetEquals(answers.MilitiaLeaders),
            "Кузьма Минин организовал сбор средств, а князь Дмитрий Пожарский возглавил войско."),
        new("Первый российский император", answers.FirstEmperor,
            answers.FirstEmperor == "Пётр I",
            "Пётр I принял императорский титул в 1721 году."),
        new("Отмена крепостного права", answers.ReformYear.ToString(),
            answers.ReformYear == 1861,
            "Александр II подписал манифест об отмене крепостного права в 1861 году."),
        new("Первый полёт человека в космос",
            answers.FirstFlight?.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture),
            answers.FirstFlight?.Date == GagarinFlight,
            "Юрий Гагарин отправился в космос 12 апреля 1961 года на корабле «Восток»."),
        new("Экипаж «Восхода-1»", answers.CrewSize.ToString(),
            answers.CrewSize == 3,
            "В экипаже были три человека: Владимир Комаров, Константин Феоктистов и Борис Егоров.")
    ];
}

public sealed record ReviewItem(string Topic, string? Answer, bool IsCorrect, string Explanation)
{
    public string GivenAnswer => $"Ваш ответ: {Answer ?? "нет ответа"}";
    public string Mark => IsCorrect ? "Верно · 1 балл" : "0 баллов";
}
