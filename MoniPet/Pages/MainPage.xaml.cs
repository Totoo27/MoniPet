using MoniPet.Models;
using MoniPet.PageModels;

namespace MoniPet.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}