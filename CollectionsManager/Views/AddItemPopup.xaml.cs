using CollectionsManager.ViewModels;
using CommunityToolkit.Maui.Views;

namespace CollectionsManager.Views;

public partial class AddItemPopup : Popup
{
	public AddItemPopup(AddItemViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;

		vm.CloseAction = result => Close(result);
    }
}