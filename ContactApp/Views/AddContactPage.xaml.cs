using ContactApp.ViewModels;

namespace ContactApp.Views;

public partial class AddContactPage : ContentPage
{
    private ContactViewModel _viewModel;

    public AddContactPage()
    {
        InitializeComponent();
        _viewModel = new ContactViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _viewModel.AddContactCommand.Execute(null);
        await Navigation.PushAsync(new ContactsPage(_viewModel));
    }
}