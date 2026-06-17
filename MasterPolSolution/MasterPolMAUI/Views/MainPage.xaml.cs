using MasterPolMAUI.Models;
using MasterPolMAUI.ViewModels;

namespace MasterPolMAUI
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();

            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            _viewModel.LoadPartners();
        }

        private async void AddPartner_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(
                new Views.PartnerEditPage());
        }

        private async void HistoryPartner_Clicked(object sender, EventArgs e)
        {
            if (sender is not Button button ||
                button.BindingContext is not PartnerDto partner)
            {
                return;
            }

            await Navigation.PushAsync(
                new Views.PartnerHistoryPage(partner));
        }

        private async void EditPartner_Clicked(object sender, EventArgs e)
        {
            if (sender is not Button button ||
                button.BindingContext is not PartnerDto partner)
            {
                return;
            }

            await Navigation.PushAsync(
                new Views.PartnerEditPage(partner));
        }
    }
}