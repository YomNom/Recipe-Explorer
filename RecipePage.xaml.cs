namespace yongjy_RecipeExplorer;

public partial class RecipePage : ContentPage
{
	public List<Recipe> recipe_list = new List<Recipe>()
	{
		new Recipe(){ Name="French Toast with Fruit",Description="French toast with blueberries and bananas.",ImageName="frenchtoast.jpg",ImageCredits="Joseph Gonzales on Unsplash"},
		new Recipe(){ Name="Breakfast Burger",Description="A flavorful burger with egg and ham.",ImageName="breakfastburger.jpg",ImageCredits = "Chad Montano on Unsplash"},
		new Recipe(){ Name="Meatballs",Description="Meatballs, so good by themselves and on anything you want.",ImageName="meatballs.jpg",ImageCredits = "Emiliano Vittoroiosi on Unsplash"},
		new Recipe(){ Name="Grilled Salmon",Description="Wood grilled salmon on caprese salad.",ImageName="grilledsalmon.jpg",ImageCredits = "Caroline Attwood on Unsplash"},
		new Recipe(){ Name="Red Velvet Cupcake",Description="A sweet and velvety red cupcake that's not too sweet.",ImageName="velvetcupcake.jpg",ImageCredits = "Luisana Zerpa on Unsplash"}
	};
    public RecipePage()
	{
		InitializeComponent(); 
		LvRecipes.ItemsSource = recipe_list;
	}
	private void LvRecipes_ItemSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Recipe;
        if (selectedItem == null) return;
        Navigation.PushAsync(new RecipeDetail(selectedItem));
        ((CollectionView)sender).SelectedItem = null;
    }
}