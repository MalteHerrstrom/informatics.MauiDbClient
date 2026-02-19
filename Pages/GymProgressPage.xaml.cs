namespace Informatics.MauiDbClient.Pages;

public partial class GymProgressPage : ContentPage
{
    public GymProgressPage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
