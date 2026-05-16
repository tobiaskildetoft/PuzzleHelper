using PuzzleHelper.Models;
using PuzzleHelper.PageModels;

namespace PuzzleHelper.Pages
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