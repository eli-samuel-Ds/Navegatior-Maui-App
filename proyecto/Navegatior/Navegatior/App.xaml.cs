using Microsoft.Extensions.DependencyInjection;

namespace Navegatior
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        protected override void OnStart()
        {
            base.OnStart();
            // La aplicación se inició
            System.Diagnostics.Debug.WriteLine("App OnStart - Aplicación iniciada");
        }
        protected override void OnSleep()
        {
            base.OnSleep();
            // La aplicación pasó a segundo plano
            System.Diagnostics.Debug.WriteLine("App OnSleep - Aplicación en segundo plano");
        }
        protected override void OnResume()
        {
            base.OnResume();
            // La aplicación regresó del segundo plano
            System.Diagnostics.Debug.WriteLine("App OnResume - Aplicación restaurada");
        }

    }
}