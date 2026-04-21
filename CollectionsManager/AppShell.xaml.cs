using CollectionsManager.Views;

namespace CollectionsManager
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CollectionPage), typeof(CollectionPage));
            Routing.RegisterRoute(nameof(ItemDetailsPopup), typeof(ItemDetailsPopup));
        }
    }
}
