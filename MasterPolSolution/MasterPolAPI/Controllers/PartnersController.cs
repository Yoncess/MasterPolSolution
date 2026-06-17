using MasterPolAPI.Data;
using MasterPolAPI.DTOs;
using MasterPolAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MasterPolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartnersController : ControllerBase
    {
        private readonly MasterPolContext _context;

        public PartnersController(MasterPolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PartnerDto>>> GetPartners()
        {
            var partners = await _context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.PartnerProducts)
                .OrderBy(p => p.Id)
                .Select(p => new PartnerDto
                {
                    Id = p.Id,
                    PartnerTypeId = p.PartnerTypeId,
                    PartnerTypeName = p.PartnerType.Name,
                    Name = p.Name,
                    DirectorLastName = p.DirectorLastName,
                    DirectorFirstName = p.DirectorFirstName,
                    DirectorMiddleName = p.DirectorMiddleName,
                    DirectorFullName =
                        p.DirectorLastName + " " +
                        p.DirectorFirstName + " " +
                        (p.DirectorMiddleName ?? ""),
                    Email = p.Email,
                    Phone = p.Phone,
                    PostalCode = p.PostalCode,
                    Region = p.Region,
                    City = p.City,
                    Street = p.Street,
                    House = p.House,
                    FullAddress =
                        p.PostalCode + ", " +
                        p.Region + ", " +
                        p.City + ", " +
                        p.Street + ", " +
                        p.House,
                    Inn = p.Inn,
                    Rating = p.Rating,
                    Discount = CalculateDiscount(
                        p.PartnerProducts.Sum(pp => pp.Quantity))
                })
                .ToListAsync();

            return Ok(partners);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PartnerDto>> GetPartner(int id)
        {
            var partner = await _context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.PartnerProducts)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (partner == null)
            {
                return NotFound("Партнер не найден.");
            }

            var partnerDto = new PartnerDto
            {
                Id = partner.Id,
                PartnerTypeId = partner.PartnerTypeId,
                PartnerTypeName = partner.PartnerType.Name,
                Name = partner.Name,
                DirectorLastName = partner.DirectorLastName,
                DirectorFirstName = partner.DirectorFirstName,
                DirectorMiddleName = partner.DirectorMiddleName,
                DirectorFullName =
                    partner.DirectorLastName + " " +
                    partner.DirectorFirstName + " " +
                    (partner.DirectorMiddleName ?? ""),
                Email = partner.Email,
                Phone = partner.Phone,
                PostalCode = partner.PostalCode,
                Region = partner.Region,
                City = partner.City,
                Street = partner.Street,
                House = partner.House,
                FullAddress =
                    partner.PostalCode + ", " +
                    partner.Region + ", " +
                    partner.City + ", " +
                    partner.Street + ", " +
                    partner.House,
                Inn = partner.Inn,
                Rating = partner.Rating,
                Discount = CalculateDiscount(
                    partner.PartnerProducts.Sum(pp => pp.Quantity))
            };

            return Ok(partnerDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePartner(PartnerCreateDto partnerDto)
        {
            var validationError = await ValidatePartnerAsync(partnerDto);

            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var nextId = await _context.Partners
                .MaxAsync(p => p.Id) + 1;

            var partner = new Partner
            {
                Id = nextId,
                PartnerTypeId = partnerDto.PartnerTypeId,
                Name = partnerDto.Name,
                DirectorLastName = partnerDto.DirectorLastName,
                DirectorFirstName = partnerDto.DirectorFirstName,
                DirectorMiddleName = partnerDto.DirectorMiddleName,
                Email = partnerDto.Email,
                Phone = partnerDto.Phone,
                PostalCode = partnerDto.PostalCode,
                Region = partnerDto.Region,
                City = partnerDto.City,
                Street = partnerDto.Street,
                House = partnerDto.House,
                Inn = partnerDto.Inn,
                Rating = partnerDto.Rating
            };

            _context.Partners.Add(partner);

            await _context.SaveChangesAsync();

            return Ok(partner.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePartner(
            int id,
            PartnerUpdateDto partnerDto)
        {
            if (id != partnerDto.Id)
            {
                return BadRequest("ID партнера не совпадает.");
            }

            var validationError = await ValidatePartnerAsync(partnerDto);

            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var partner = await _context.Partners
                .FirstOrDefaultAsync(p => p.Id == id);

            if (partner == null)
            {
                return NotFound("Партнер не найден.");
            }

            partner.PartnerTypeId = partnerDto.PartnerTypeId;
            partner.Name = partnerDto.Name;
            partner.DirectorLastName = partnerDto.DirectorLastName;
            partner.DirectorFirstName = partnerDto.DirectorFirstName;
            partner.DirectorMiddleName = partnerDto.DirectorMiddleName;
            partner.Email = partnerDto.Email;
            partner.Phone = partnerDto.Phone;
            partner.PostalCode = partnerDto.PostalCode;
            partner.Region = partnerDto.Region;
            partner.City = partnerDto.City;
            partner.Street = partnerDto.Street;
            partner.House = partnerDto.House;
            partner.Inn = partnerDto.Inn;
            partner.Rating = partnerDto.Rating;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("{partnerId}/ProductsHistory")]
        public async Task<ActionResult<List<PartnerProductHistoryDto>>> GetProductsHistory(int partnerId)
        {
            var partnerExists = await _context.Partners
                .AnyAsync(p => p.Id == partnerId);

            if (!partnerExists)
            {
                return NotFound("Партнер не найден.");
            }

            var history = await _context.PartnerProducts
                .Where(pp => pp.PartnerId == partnerId)
                .Include(pp => pp.Product)
                .OrderByDescending(pp => pp.SaleDate)
                .Select(pp => new PartnerProductHistoryDto
                {
                    Id = pp.Id,
                    ProductName = pp.Product.Name,
                    Quantity = pp.Quantity,
                    SaleDate = pp.SaleDate
                })
                .ToListAsync();

            return Ok(history);
        }

        private async Task<string?> ValidatePartnerAsync(
            PartnerCreateDto partnerDto)
        {
            if (string.IsNullOrWhiteSpace(partnerDto.Name))
            {
                return "Введите наименование партнера.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.DirectorLastName))
            {
                return "Введите фамилию директора.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.DirectorFirstName))
            {
                return "Введите имя директора.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.Email))
            {
                return "Введите email компании.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.Phone))
            {
                return "Введите телефон компании.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.PostalCode) ||
                string.IsNullOrWhiteSpace(partnerDto.Region) ||
                string.IsNullOrWhiteSpace(partnerDto.City) ||
                string.IsNullOrWhiteSpace(partnerDto.Street) ||
                string.IsNullOrWhiteSpace(partnerDto.House))
            {
                return "Заполните все поля адреса.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.Inn))
            {
                return "Введите ИНН партнера.";
            }

            if (partnerDto.Rating < 0)
            {
                return "Рейтинг должен быть неотрицательным числом.";
            }

            var partnerTypeExists = await _context.PartnerTypes
                .AnyAsync(pt => pt.Id == partnerDto.PartnerTypeId);

            if (!partnerTypeExists)
            {
                return "Выбранный тип партнера не найден.";
            }

            return null;
        }

        private async Task<string?> ValidatePartnerAsync(
            PartnerUpdateDto partnerDto)
        {
            if (string.IsNullOrWhiteSpace(partnerDto.Name))
            {
                return "Введите наименование партнера.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.DirectorLastName))
            {
                return "Введите фамилию директора.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.DirectorFirstName))
            {
                return "Введите имя директора.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.Email))
            {
                return "Введите email компании.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.Phone))
            {
                return "Введите телефон компании.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.PostalCode) ||
                string.IsNullOrWhiteSpace(partnerDto.Region) ||
                string.IsNullOrWhiteSpace(partnerDto.City) ||
                string.IsNullOrWhiteSpace(partnerDto.Street) ||
                string.IsNullOrWhiteSpace(partnerDto.House))
            {
                return "Заполните все поля адреса.";
            }

            if (string.IsNullOrWhiteSpace(partnerDto.Inn))
            {
                return "Введите ИНН партнера.";
            }

            if (partnerDto.Rating < 0)
            {
                return "Рейтинг должен быть неотрицательным числом.";
            }

            var partnerTypeExists = await _context.PartnerTypes
                .AnyAsync(pt => pt.Id == partnerDto.PartnerTypeId);

            if (!partnerTypeExists)
            {
                return "Выбранный тип партнера не найден.";
            }

            return null;
        }

        private static int CalculateDiscount(int totalQuantity)
        {
            if (totalQuantity > 300000)
            {
                return 15;
            }

            if (totalQuantity >= 50000)
            {
                return 10;
            }

            if (totalQuantity >= 10000)
            {
                return 5;
            }

            return 0;
        }
    }
}