using MoniPet.ViewModels;

namespace MoniPet
{
    public partial class PetPage : ContentPage
    {
        public PetPage(PetViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
