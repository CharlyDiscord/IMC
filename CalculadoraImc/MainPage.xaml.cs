using CalculadoraImc.ViewModels;

namespace CalculadoraImc
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new ImcViewModel();
        }

        
    }
}
