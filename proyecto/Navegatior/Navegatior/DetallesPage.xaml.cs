namespace Navegatior;

public partial class DetallesPage : ContentPage
{
	public DetallesPage()
	{
        InitializeComponent();
	}
    private async void OnRegresarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}