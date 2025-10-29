using System.Runtime.ConstrainedExecution;
using AnimalMatchingGame.Extensions;
using Microsoft.Extensions.Logging;

namespace AnimalMatchingGame;

public partial class MainPage : ContentPage, IAnimalMatchingGameUserInterface
{

	private readonly ILogger<MainPage> _log;

	private int _tenthsOfASecondElapsed;
	private bool _gameOver = false;
	
	private AnimalMatchingGamePresenter? _presenter = null;

	public MainPage(ILogger<MainPage> log) // log dependency injection
	{
		InitializeComponent();
		_log = log;
		_presenter = new AnimalMatchingGamePresenter(this);
		_gameOver = false;
		_tenthsOfASecondElapsed = 0;
		_log.LogInformation("Hello from MAUI!");
	}

	private void PlayAgainButton_Clicked(object sender, EventArgs e)
	{
		_log.LogInformation("Play Again button clicked");
		this._gameOver = false;
		_presenter?.StartNewGameClicked();
		// Dispatcher.StartTimer(TimeSpan.FromSeconds(.1), TimerTick);
	}	


	private bool TimerTick()
	{
		if (!this.IsLoaded) return false;

		_tenthsOfASecondElapsed++;
		string timeText = "Time elapsed: " + (_tenthsOfASecondElapsed / 10F).ToString("0.0s");
		UpdateTimeElapsedText(timeText);

		if (this._gameOver)
		{
			_tenthsOfASecondElapsed = 0;
			return false;
		}

		return true;
	}

	public void ShowPlayAgainButton()
	{
		PlayAgainButton.IsVisible = true;
	}

	public void HidePlayAgainButton()
	{
		PlayAgainButton.IsVisible = false;
	}

	public void SetupGameBoard(List<String> animalEmoji)
	{
		int index = 0;
		foreach (var button in AnimalButtons.Children.OfType<Button>())
		{
			button.Text = animalEmoji[index++];
		}
	}

	public void HideGameBoard()
	{
		AnimalButtons.IsVisible = false;
	}	

	public void ShowGameBoard()
	{
		AnimalButtons.IsVisible = true;
	}

	public void ClearCell(int index)
	{
		var button = AnimalButtons.Children.OfType<Button>().ElementAt(index);
		button.Text = " ";
	}

	public void SelectCell(int index)
	{
		var button = AnimalButtons.Children.OfType<Button>().ElementAt(index);
		button.BackgroundColor = Colors.Red;
	}

	public void UnselectCell(int index)
	{
		var button = AnimalButtons.Children.OfType<Button>().ElementAt(index);
		button.BackgroundColor = Colors.LightBlue;
	}
		
	private void Button_Clicked(object sender, EventArgs e)
	{
		if (sender is Button buttonClicked)
		{
			int index = int.Parse(buttonClicked.AutomationId);
			_presenter?.CellClicked(index);
		}
	}

	public void UpdateTimeElapsedText(string text)
	{
		TimeElapsed.Text = text;
	}

	public void GameOver() 
	{
		this._gameOver = true;
	}
	
}
 