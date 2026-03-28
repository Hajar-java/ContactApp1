using ContactApp.ViewModels;

namespace ContactApp.Views;

public partial class ContactsPage : ContentPage
{
    public ContactsPage(ContactViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var contact = e.CurrentSelection.FirstOrDefault() as ContactApp.Models.Contact;

        if (contact != null)
        {
            await Navigation.PushAsync(new ContactDetailsPage(contact));
        }
    }
}