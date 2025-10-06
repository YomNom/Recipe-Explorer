namespace yongjy_RecipeExplorer;

public partial class RecipeDetail : ContentPage
{
	public RecipeDetail(Recipe Recipe)
	{
		InitializeComponent();
        RecipeImage.Source = Recipe.ImageName;
        LblImageCredit.Text = "Image From " + Recipe.ImageCredits; 
        LblRecipeName.Text = Recipe.Name;
        LblRecipeDescription.Text = Recipe.Description;
    }
}