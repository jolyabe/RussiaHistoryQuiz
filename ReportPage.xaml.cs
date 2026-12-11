namespace RussiaHistoryQuiz;

public partial class ReportPage : ContentPage
{
    internal ReportPage(SurveyAnswers answers)
    {
        InitializeComponent();

        var review = HistoryReview.Mark(answers);
        ScoreLine.Text = $"{review.Count(item => item.IsCorrect)} из {review.Count}";
        SemanticProperties.SetDescription(ScoreLine, $"Правильных ответов: {ScoreLine.Text}");
        NameLine.Text = $"Участник: {answers.Name}";
        NoteLine.Text = answers.WantsToLeaveNote
            ? string.IsNullOrEmpty(answers.Note) ? "Заметка оставлена пустой." : answers.Note
            : "Без заметки.";
        BindableLayout.SetItemsSource(ReviewList, review);
    }

    private async void CloseReport(object? sender, EventArgs e)
    {
        BackButton.IsEnabled = false;
        await Navigation.PopModalAsync();
    }
}
