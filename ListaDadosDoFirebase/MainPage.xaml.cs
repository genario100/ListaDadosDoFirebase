using ListaDadosDoFirebase.Views;

namespace ListaDadosDoFirebase
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new Dados_Na_Lista());
            
            
        }
    }
}
