namespace jescobarS3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Abre el Login como primera pantalla
            MainPage = new NavigationPage(new jescobarS3.Views.Login());
        }
    }


}