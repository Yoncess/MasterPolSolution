using MasterPolMAUI.Models;
using MasterPolMAUI.ViewModels;

namespace MasterPolMAUI.Views
{
    public partial class PartnerEditPage : ContentPage
    {
        private readonly PartnerEditViewModel _viewModel;

        public PartnerEditPage()
        {
            InitializeComponent();

            _viewModel = new PartnerEditViewModel();

            BindingContext = _viewModel;
        }

        public PartnerEditPage(PartnerDto partner)
        {
            InitializeComponent();

            _viewModel = new PartnerEditViewModel(partner);

            BindingContext = _viewModel;
        }

        private async void Back_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void Save_Clicked(object sender, EventArgs e)
        {
            var error = await _viewModel.SavePartnerAsync();

            if (error != null)
            {
                await DisplayAlert(
                    "Ошибка",
                    error,
                    "OK");

                return;
            }

            await DisplayAlert(
                "Информация",
                "Данные партнера успешно сохранены.",
                "OK");

            await Navigation.PopAsync();
        }
    }
}