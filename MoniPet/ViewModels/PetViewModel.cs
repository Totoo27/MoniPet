

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using static System.Net.Mime.MediaTypeNames;

namespace MoniPet.ViewModels
{
    [QueryProperty("Title", "Text")]
    public partial class PetViewModel : ObservableObject
    {
        [ObservableProperty]
        string title;

        [ObservableProperty]
        ObservableCollection<string> tasks;

        [ObservableProperty]
        public string text;

        public PetViewModel()
        {
            tasks = new ObservableCollection<string>();
        }

        [RelayCommand]
        void Add()
        {
            if (string.IsNullOrWhiteSpace(Text)) return;
            tasks.Add(Text);
            Text = string.Empty;
        }

        [RelayCommand]
        void Delete(string deletedText)
        {
            if (tasks.Contains(deletedText))
            {
                tasks.Remove(deletedText);
            }
        }

    }
}
