using System.Globalization;

namespace RussiaHistoryQuiz;

public partial class SurveyPage : ContentPage
{
    private enum Era { Rus, Empire, Space }

    private readonly DateTime? _initialFlightDate;
    private readonly double _initialCrewSize;

    public SurveyPage()
    {
        InitializeComponent();
        _initialFlightDate = FirstFlight.Date;
        _initialCrewSize = CrewSize.Value;
        UpdateEra(Era.Rus);
    }

    private async void SelectRus(object? sender, EventArgs e) => await OpenEraAsync(Era.Rus);
    private async void SelectEmpire(object? sender, EventArgs e) => await OpenEraAsync(Era.Empire);
    private async void SelectSpace(object? sender, EventArgs e) => await OpenEraAsync(Era.Space);

    private Task OpenEraAsync(Era era)
    {
        UpdateEra(era);
        return Questions.ScrollToAsync(0, 0, false);
    }

    private void UpdateEra(Era era)
    {
        RusPanel.IsVisible = era == Era.Rus;
        EmpirePanel.IsVisible = era == Era.Empire;
        SpacePanel.IsVisible = era == Era.Space;

        SetTabAppearance(RusNav, RusCompact, RusPanel.IsVisible);
        SetTabAppearance(EmpireNav, EmpireCompact, EmpirePanel.IsVisible);
        SetTabAppearance(SpaceNav, SpaceCompact, SpacePanel.IsVisible);
    }

    private static void SetTabAppearance(Button wide, Button compact, bool selected)
    {
        foreach (var button in new[] { wide, compact })
        {
            button.SetDynamicResource(BackgroundColorProperty, selected ? "Accent" : "Rail");
            button.SetDynamicResource(Button.TextColorProperty, selected ? "SelectedInk" : "RailMuted");
        }
    }

    private async void ShowReport(object? sender, EventArgs e)
    {
        var name = VisitorName.Text?.Trim();
        var yearText = ReformYear.Text?.Trim();
        var reformYear = 0;
        var validYear = yearText is { Length: 4 }
            && int.TryParse(yearText, NumberStyles.None, CultureInfo.InvariantCulture, out reformYear);

        if (string.IsNullOrEmpty(name) || !validYear)
        {
            FormMessage.Text = (string.IsNullOrEmpty(name), validYear) switch
            {
                (true, false) => "Укажите имя и введите год четырьмя цифрами.",
                (true, true) => "Укажите имя участника.",
                _ => "Введите год четырьмя цифрами."
            };
            FormMessage.IsVisible = true;
            if (!string.IsNullOrEmpty(name) && !validYear)
            {
                await OpenEraAsync(Era.Empire);
                ReformYear.Focus();
            }
            return;
        }

        FormMessage.IsVisible = false;
        var answers = CollectAnswers(name, reformYear);
        ResultButton.IsEnabled = false;
        try
        {
            await Navigation.PushModalAsync(new ReportPage(answers));
        }
        finally
        {
            ResultButton.IsEnabled = true;
        }
    }

    private SurveyAnswers CollectAnswers(string name, int reformYear)
    {
        var militia = new List<string>();
        if (MininChoice.IsChecked) militia.Add("Кузьма Минин");
        if (SusaninChoice.IsChecked) militia.Add("Иван Сусанин");
        if (PozharskyChoice.IsChecked) militia.Add("Дмитрий Пожарский");

        var emperor = EmperorOptions.Children.OfType<RadioButton>().FirstOrDefault(option => option.IsChecked);
        return new SurveyAnswers(
            name,
            BattleLeader.SelectedItem as string,
            militia,
            emperor?.Value as string,
            reformYear,
            FirstFlight.Date,
            (int)CrewSize.Value,
            IncludeNote.IsToggled,
            IncludeNote.IsToggled ? VisitorNote.Text?.Trim() : null);
    }

    private async void ResetSurvey(object? sender, EventArgs e)
    {
        VisitorName.Text = string.Empty;
        ReformYear.Text = string.Empty;
        BattleLeader.SelectedIndex = -1;
        foreach (var option in EmperorOptions.Children.OfType<RadioButton>())
        {
            option.IsChecked = false;
        }

        MininChoice.IsChecked = SusaninChoice.IsChecked = PozharskyChoice.IsChecked = false;
        FirstFlight.Date = _initialFlightDate;
        CrewSize.Value = _initialCrewSize;
        IncludeNote.IsToggled = false;
        VisitorNote.Text = string.Empty;
        FormMessage.Text = string.Empty;
        FormMessage.IsVisible = false;
        await OpenEraAsync(Era.Rus);
    }
}
