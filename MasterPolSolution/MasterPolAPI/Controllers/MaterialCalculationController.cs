using MasterPolAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MasterPolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialCalculationController : ControllerBase
    {
        private readonly MaterialCalculationService _calculationService;

        public MaterialCalculationController(
            MaterialCalculationService calculationService)
        {
            _calculationService = calculationService;
        }

        [HttpGet]
        public async Task<ActionResult<int>> CalculateRequiredMaterial(
            int productTypeId,
            int materialTypeId,
            int productQuantity,
            double width,
            double length)
        {
            var result = await _calculationService
                .CalculateRequiredMaterialAsync(
                    productTypeId,
                    materialTypeId,
                    productQuantity,
                    width,
                    length);

            return Ok(result);
        }
    }
}