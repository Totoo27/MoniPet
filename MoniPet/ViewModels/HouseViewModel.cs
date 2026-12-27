

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using static System.Net.Mime.MediaTypeNames;

namespace MoniPet.ViewModels
{
    [QueryProperty("Title", "Text")]
    public partial class HouseViewModel : ObservableObject
    {
        [ObservableProperty]
        string title;

        [ObservableProperty]
        ObservableCollection<string> pets;

        [ObservableProperty]
        public string text;

        public HouseViewModel()
        {
            pets = new ObservableCollection<string>();
        }

        [RelayCommand]
        void Add()
        {
            if (string.IsNullOrWhiteSpace(Text)) return;
            pets.Add(Text);
            Text = string.Empty;
        }

        [RelayCommand]
        void Delete(string deletedText)
        {
            if (pets.Contains(deletedText))
            {
                pets.Remove(deletedText);
            }
        }

        [RelayCommand]
        async Task Tap(string pageText)
        {
            await Shell.Current.GoToAsync($"{nameof(PetPage)}?Text={pageText}");
        }

    }
}
