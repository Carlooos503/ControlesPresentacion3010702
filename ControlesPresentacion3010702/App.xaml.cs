using Microsoft.Extensions.DependencyInjection;

namespace ControlesPresentacion3010702
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new EjemploControlesPresentacion();
        }

       
    }
}