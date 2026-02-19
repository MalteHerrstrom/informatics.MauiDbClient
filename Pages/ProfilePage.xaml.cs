namespace Informatics.MauiDbClient.Pages;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    private void OnEditProfileClicked(object sender, EventArgs e)
    {
        EditPanel.IsVisible = true;
    }

    private void OnCancelEditClicked(object sender, EventArgs e)
    {
        EditPanel.IsVisible = false;
    }

    private async void OnOpenGymProgressClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(GymProgressPage));
    }
}
