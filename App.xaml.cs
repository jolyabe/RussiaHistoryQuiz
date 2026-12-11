using Microsoft.Extensions.DependencyInjection;

namespace RussiaHistoryQuiz;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
        UserAppTheme = AppTheme.Light;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
        var window = new Window(new SurveyPage()) { Title = "Лента времени" };
#if WINDOWS
        window.Width = 1000;
        window.Height = 700;
        window.MinimumWidth = 390;
        window.MinimumHeight = 520;
#endif
        return window;
	}
}
