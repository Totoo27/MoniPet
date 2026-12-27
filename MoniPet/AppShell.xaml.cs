namespace MoniPet
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(HousePage), typeof(HousePage));
            Routing.RegisterRoute(nameof(PetPage), typeof(PetPage));
        }
    }
}
