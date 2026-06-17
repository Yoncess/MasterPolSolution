using System.Collections.ObjectModel;
using System.ComponentModel;
using MasterPolMAUI.Models;
using MasterPolMAUI.Services;

namespace MasterPolMAUI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly PartnerService _partnerService;

        private bool _isLoading;

        public ObservableCollection<PartnerDto> Partners { get; set; }
            = new();

        public event PropertyChangedEventHandler? PropertyChanged;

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

        public MainViewModel()
        {
            _partnerService = new PartnerService();

            LoadPartners();
        }

        public async void LoadPartners()
        {
            try
            {
                IsLoading = true;

                var partners = await _partnerService.GetPartnersAsync();

                Partners.Clear();

                foreach (var partner in partners)
                {
                    Partners.Add(partner);
                }

                if (Partners.Count == 0)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Информация",
                        "Список партнеров пуст.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Ошибка",
                    "Не удалось загрузить список партнеров.\n\n" +
                    "Проверьте, что API запущен и база данных доступна.\n\n" +
                    ex.Message,
                    "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}