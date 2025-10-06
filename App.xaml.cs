namespace yongjy_RecipeExplorer
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new RecipePage());
        }
    }
}
