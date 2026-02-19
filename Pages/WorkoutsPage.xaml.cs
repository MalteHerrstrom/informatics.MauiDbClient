namespace Informatics.MauiDbClient.Pages;

public partial class WorkoutsPage : ContentPage
{
    public WorkoutsPage()
    {
        InitializeComponent();
    }

    private async void OnCreateWorkoutClicked(object sender, EventArgs e)
    {
        await DisplayActionSheet(
            "Create Workout",
            "Cancel",
            null,
            "Choose from preset",
            "Create your own");
    }
}
