using System.Collections.ObjectModel;
using System.ComponentModel;
using MasterPolMAUI.Models;
using MasterPolMAUI.Services;

namespace MasterPolMAUI.ViewModels
{
    public class PartnerEditViewModel : INotifyPropertyChanged
    {
        private readonly PartnerService _partnerService;

        private readonly PartnerTypeService _partnerTypeService;

        private PartnerTypeDto? _selectedPartnerType;

        private int? _partnerId;

        private int? _partnerTypeId;

        public ObservableCollection<PartnerTypeDto> PartnerTypes { get; set; }
            = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        public string PageTitle { get; set; } = "Добавление партнера";

        public string Name { get; set; } = string.Empty;

        public string DirectorLastName { get; set; } = string.Empty;

        public string DirectorFirstName { get; set; } = string.Empty;

        public string? DirectorMiddleName { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Street { get; set; } = string.Empty;

        public string House { get; set; } = string.Empty;

        public string Inn { get; set; } = string.Empty;

        public string Rating { get; set; } = string.Empty;

        public PartnerTypeDto? SelectedPartnerType
        {
            get => _selectedPartnerType;
            set
            {
                if (_selectedPartnerType != value)
                {
                    _selectedPartnerType = value;

                    OnPropertyChanged(nameof(SelectedPartnerType));
                }
            }
        }

        public PartnerEditViewModel()
        {
            _partnerService = new PartnerService();

            _partnerTypeService = new PartnerTypeService();

            LoadPartnerTypes();
        }

        public PartnerEditViewModel(PartnerDto partner) : this()
        {
            _partnerId = partner.Id;

            _partnerTypeId = partner.PartnerTypeId;

            PageTitle = "Редактирование партнера";

            Name = partner.Name;
            DirectorLastName = partner.DirectorLastName;
            DirectorFirstName = partner.DirectorFirstName;
            DirectorMiddleName = partner.DirectorMiddleName;
            Email = partner.Email;
            Phone = partner.Phone;
            PostalCode = partner.PostalCode;
            Region = partner.Region;
            City = partner.City;
            Street = partner.Street;
            House = partner.House;
            Inn = partner.Inn;
            Rating = partner.Rating.ToString();

            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(DirectorLastName));
            OnPropertyChanged(nameof(DirectorFirstName));
            OnPropertyChanged(nameof(DirectorMiddleName));
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(Phone));
            OnPropertyChanged(nameof(PostalCode));
            OnPropertyChanged(nameof(Region));
            OnPropertyChanged(nameof(City));
            OnPropertyChanged(nameof(Street));
            OnPropertyChanged(nameof(House));
            OnPropertyChanged(nameof(Inn));
            OnPropertyChanged(nameof(Rating));
        }

        public async void LoadPartnerTypes()
        {
            try
            {
                var partnerTypes = await _partnerTypeService.GetPartnerTypesAsync();

                PartnerTypes.Clear();

                foreach (var partnerType in partnerTypes)
                {
                    PartnerTypes.Add(partnerType);
                }

                if (_partnerTypeId != null)
                {
                    SelectedPartnerType = PartnerTypes
                        .FirstOrDefault(pt => pt.Id == _partnerTypeId);
                }
            }
            catch
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "Ошибка",
                    "Не удалось загрузить типы партнеров. Проверьте запуск API.",
                    "OK");
            }
        }

        public async Task<string?> SavePartnerAsync()
        {
            var validationError = ValidateFields();

            if (validationError != null)
            {
                return validationError;
            }

            var rating = int.Parse(Rating);

            if (_partnerId == null)
            {
                var createDto = new PartnerCreateDto
                {
                    PartnerTypeId = SelectedPartnerType!.Id,
                    Name = Name,
                    DirectorLastName = DirectorLastName,
                    DirectorFirstName = DirectorFirstName,
                    DirectorMiddleName = DirectorMiddleName,
                    Email = Email,
                    Phone = Phone,
                    PostalCode = PostalCode,
                    Region = Region,
                    City = City,
                    Street = Street,
                    House = House,
                    Inn = Inn,
                    Rating = rating
                };

                return await _partnerService.CreatePartnerAsync(createDto);
            }

            var updateDto = new PartnerUpdateDto
            {
                Id = _partnerId.Value,
                PartnerTypeId = SelectedPartnerType!.Id,
                Name = Name,
                DirectorLastName = DirectorLastName,
                DirectorFirstName = DirectorFirstName,
                DirectorMiddleName = DirectorMiddleName,
                Email = Email,
                Phone = Phone,
                PostalCode = PostalCode,
                Region = Region,
                City = City,
                Street = Street,
                House = House,
                Inn = Inn,
                Rating = rating
            };

            return await _partnerService.UpdatePartnerAsync(updateDto);
        }

        private string? ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return "Введите наименование партнера.";
            }

            if (SelectedPartnerType == null)
            {
                return "Выберите тип партнера.";
            }

            if (string.IsNullOrWhiteSpace(DirectorLastName))
            {
                return "Введите фамилию директора.";
            }

            if (string.IsNullOrWhiteSpace(DirectorFirstName))
            {
                return "Введите имя директора.";
            }

            if (string.IsNullOrWhiteSpace(Phone))
            {
                return "Введите телефон компании.";
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                return "Введите email компании.";
            }

            if (string.IsNullOrWhiteSpace(PostalCode) ||
                string.IsNullOrWhiteSpace(Region) ||
                string.IsNullOrWhiteSpace(City) ||
                string.IsNullOrWhiteSpace(Street) ||
                string.IsNullOrWhiteSpace(House))
            {
                return "Заполните все поля адреса.";
            }

            if (string.IsNullOrWhiteSpace(Inn))
            {
                return "Введите ИНН партнера.";
            }

            if (!int.TryParse(Rating, out var rating))
            {
                return "Рейтинг должен быть целым числом.";
            }

            if (rating < 0)
            {
                return "Рейтинг должен быть неотрицательным числом.";
            }

            return null;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}