using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Xml.Linq;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace ContactApp.ViewModels
{
    public partial class ContactViewModel : ObservableObject
    {
        [ObservableProperty]
        string name;

        [ObservableProperty]
        string email;

        [ObservableProperty]
        string phone;

        [ObservableProperty]
        string description;

        public ObservableCollection<ContactApp.Models.Contact> Contacts { get; set; } = new();

        [RelayCommand]
        void AddContact()
        {
            Contacts.Add(new ContactApp.Models.Contact
            {
                Name = Name,
                Email = Email,
                Phone = Phone,
                Description = Description
            });

            Name = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Description = string.Empty;
        }
    }
}