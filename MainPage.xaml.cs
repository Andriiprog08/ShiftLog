using System.Data;
using System.Globalization;
using Android.Text.Format;
namespace ShiftLog;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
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
		totalHours.Text = length.TotalHours.ToString("F2");
	}
}
