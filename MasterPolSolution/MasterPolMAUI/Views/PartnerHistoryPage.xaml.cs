using System.Collections.ObjectModel;
using System.ComponentModel;
using MasterPolMAUI.Models;
using MasterPolMAUI.Services;

namespace MasterPolMAUI.Views
{
    public partial class PartnerHistoryPage : ContentPage, INotifyPropertyChanged
    {
        private readonly PartnerProductHistoryService _historyService;

        private readonly int _partnerId;

        private bool _isLoading;

        public ObservableCollection<PartnerProductHistoryDto> History { get; set; }
            = new();

        public string PageTitle { get; set; }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;

                    OnPropertyChanged(nameof(IsLoading));
                }
            }
        }

        public PartnerHistoryPage(PartnerDto partner)
        {
            InitializeComponent();

            _historyService = new PartnerProductHistoryService();

            _partnerId = partner.Id;

            PageTitle = $"История: {partner.Name}";

            BindingContext = this;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            LoadHistory();
        }

        private async void LoadHistory()
        {
            try
            {
                IsLoading = true;

                var history = await _historyService.GetHistoryAsync(_partnerId);

                History.Clear();

                foreach (var item in history)
                {
                    History.Add(item);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Ошибка",
                    ex.Message,
                    "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void Back_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}