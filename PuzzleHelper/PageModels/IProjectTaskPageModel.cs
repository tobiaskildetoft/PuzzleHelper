using CommunityToolkit.Mvvm.Input;
using PuzzleHelper.Models;

namespace PuzzleHelper.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}