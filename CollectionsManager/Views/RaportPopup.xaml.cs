using CollectionsManager.ViewModels;
using CommunityToolkit.Maui.Views;

namespace CollectionsManager.Views;

public partial class RaportPopup : Popup
{
	public RaportPopup(RaportViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}