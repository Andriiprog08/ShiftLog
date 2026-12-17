using System.Collections.ObjectModel;
using System.Globalization;
namespace ShiftLog;

public partial class MainPage : ContentPage
{
	private double total = 0;
	/// <summary>
	/// private because only this page uses it
	/// ObservableCollection<Shift> is a list of shifts that tells the screen when something is added.
	/// = new(); creates the empty list right away.
	/// </summary>
	private ObservableCollection<Shift> myList = new();
	public MainPage()
	{
		InitializeComponent();
		listDays.ItemsSource = myList;
	}

	private async void OnAddClicked(object? sender, EventArgs e)
	{
		string firstText = firstDate.Text ?? "";
		string secondText = lastDate.Text ?? "";

		//convert firstText into data and in out give some new date
		if (!DateTime.TryParseExact(firstText, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime start))
		{
			await DisplayAlertAsync("Error", "Wrong start date", "OK");
			return;
		}

		//convert secondText to date end
		if (!DateTime.TryParseExact(secondText, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime end))
		{
			await DisplayAlertAsync("Error", "Wrong end date", "OK");
			return;
		}
		//chek date
		if (end <= start)
		{
			await DisplayAlertAsync("Error", "Wrong date", "OK");
			return;
		}

		TimeSpan length = end - start;

		//create a new Shift
		myList.Add(new Shift { Start = start, End = end, Length = length });

		total += length.TotalHours;
		totalHours.Text = total.ToString("F2");
	}
}
