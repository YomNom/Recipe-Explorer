namespace yongjy_RecipeExplorer;

public partial class RecipePage : ContentPage
{
	public List<Recipe> recipe_list = new List<Recipe>()
	{
		new Recipe(){ Name="French Toast with Fruit",Description="French toast with blueberries and bananas.",ImageName="frenchtoast.jpg",ImageCredits="Joseph Gonzales on Unsplash",Category="Breakfast",Ingredients="Bread, Milk, Flour, Blueberry, Banana", Instructions="Mix milk and flour then dip bread, panfry, and voila throw some fruit on!",PrepTime="1 hr"},
		new Recipe(){ Name="Breakfast Burger",Description="A flavorful burger with egg and ham.",ImageName="breakfastburger.jpg",ImageCredits = "Chad Montano on Unsplash",Category = "Brunch",Ingredients="Brioche Bun, Egg, Ham, Salt, Ground Beef Patty, Pepper", Instructions="Cook patty then put it on the bun. Put ham on and then put a cooked sunny side egg on there.",PrepTime="2 hr"},
		new Recipe(){ Name="Meatballs",Description="Meatballs, so good by themselves and on anything you want.",ImageName="meatballs.jpg",ImageCredits = "Emiliano Vittoroiosi on Unsplash",Category = "Italian",Ingredients="Ground Beef, Flour",Instructions="Mix beef and flour boil and toast.",PrepTime = "1 hr 30 min"},
		new Recipe(){ Name="Grilled Salmon",Description="Wood grilled salmon on caprese salad.",ImageName="grilledsalmon.jpg",ImageCredits = "Caroline Attwood on Unsplash",Category="Italian",Ingredients="Salmon, Caprese Salad, Salt", Instructions = "Pan fry salmon and put on salad.",PrepTime="1 hr"},
		new Recipe(){ Name="Red Velvet Cupcake",Description="A sweet and velvety red cupcake that's not too sweet.",ImageName="velvetcupcake.jpg",ImageCredits = "Luisana Zerpa on Unsplash",Category="Dessert",Ingredients="Flour, Red Dye, Egg, Salt, Sugar, Buttercream Frosting",Instructions = "Mix everything except icing, put in cupcake pan, shove in oven until baked, then put frosting on.", PrepTime="5 hr"}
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