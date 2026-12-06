using CommunityToolkit.Mvvm.Input;
using MoniPet.Models;

namespace MoniPet.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}