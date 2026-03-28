using ContactApp.Views;

namespace ContactApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new AddContactPage());
        }
    }
}