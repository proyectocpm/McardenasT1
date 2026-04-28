using Microsoft.Extensions.DependencyInjection;

namespace CardenasS1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.Vhome());
        }
    }
}