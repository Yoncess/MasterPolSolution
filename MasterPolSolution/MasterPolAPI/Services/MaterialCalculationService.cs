using MasterPolAPI.Data;
using MasterPolAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MasterPolAPI.Services
{
    public class MaterialCalculationService
    {
        private readonly MasterPolContext _context;

        public MaterialCalculationService(MasterPolContext context)
        {
            _context = context;
        }

        public async Task<int> CalculateRequiredMaterialAsync(
            int productTypeId,
            int materialTypeId,
            int productQuantity,
            double width,
            double length)
        {
            if (productTypeId <= 0 ||
                materialTypeId <= 0 ||
                productQuantity <= 0 ||
                width <= 0 ||
                length <= 0)
            {
                return -1;
            }

            var productType = await _context.ProductTypes
                .FirstOrDefaultAsync(pt => pt.Id == productTypeId);

            if (productType == null)
            {
                return -1;
            }

            var materialType = await _context.MaterialTypes
                .FirstOrDefaultAsync(mt => mt.Id == materialTypeId);

            if (materialType == null)
            {
                return -1;
            }

            var widthDecimal = Convert.ToDecimal(width);
            var lengthDecimal = Convert.ToDecimal(length);

            var materialForOneProduct =
                widthDecimal * lengthDecimal * productType.Coefficient;

            var materialWithoutDefect =
                materialForOneProduct * productQuantity;

            var materialWithDefect =
                materialWithoutDefect *
                (1 + materialType.DefectPercentage / 100);

            return (int)Math.Ceiling(materialWithDefect);
        }
    }
}