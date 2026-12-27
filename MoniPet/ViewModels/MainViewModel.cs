using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace MoniPet.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        ObservableCollection<string> houses;

        [ObservableProperty]
        public string text;

        public MainViewModel()
        {
            houses = new ObservableCollection<string>();
        }

        [RelayCommand]
        void Add()
        {
            if (string.IsNullOrWhiteSpace(Text)) return;
            houses.Add(Text);
            Text = string.Empty;
        }

        [RelayCommand]
        void Delete(string deletedText)
        {
            if (houses.Contains(deletedText))
            {
                houses.Remove(deletedText);
            }
        }

        [RelayCommand]
        async Task Tap(string pageText)
        {
            await Shell.Current.GoToAsync($"{nameof(HousePage)}?Text={pageText}");
        }

    }
}
