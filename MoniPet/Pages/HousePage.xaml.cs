using MoniPet.ViewModels;

namespace MoniPet
{
    public partial class HousePage : ContentPage
    {
        public HousePage(HouseViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
