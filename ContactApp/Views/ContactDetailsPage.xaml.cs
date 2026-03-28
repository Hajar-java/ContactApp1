namespace ContactApp.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(ContactApp.Models.Contact contact)
    {
        InitializeComponent();
        BindingContext = contact;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}