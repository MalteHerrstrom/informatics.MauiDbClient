using Informatics.MauiDbClient.ViewModels;

namespace Informatics.MauiDbClient.Pages;

public partial class DepartmentsPage : ContentPage
{
    public DepartmentsPage(DepartmentsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        var viewModel = BindingContext as DepartmentsViewModel;
        viewModel?.RefreshCommand.Execute(null);
    }
}
