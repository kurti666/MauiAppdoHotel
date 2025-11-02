using Microsoft.Maui.Controls;
using MauiAppHotel.Views;

namespace MauiAppdoHotel
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new ContratacaoHospedagem());
        }
    }
}
