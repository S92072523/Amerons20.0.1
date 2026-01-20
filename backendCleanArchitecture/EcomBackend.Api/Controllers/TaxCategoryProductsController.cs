using AutoMapper;
using EcomBackend.Application.DTOs.Pricing;
using EcomBackend.Application.Interfaces.Pricing;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/products-by-tax-category")]
    public class TaxCategoryProductsController : ControllerBase
    {
        private readonly ITaxCategoryProductsRepository _repo;
        private readonly IMapper _mapper;

        public TaxCategoryProductsController(ITaxCategoryProductsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<TaxCategoryProductDto>>(items);

            var columns = new[]
            {
                new { key = "taxCategoryId", label = "TaxCategoryId" },
                new { key = "taxCategoryCode", label = "TaxCategoryCode" },
                new { key = "taxCategoryDescription", label = "TaxCategoryDescription" },
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "skuRoot", label = "SkuRoot" },
                new { key = "status", label = "Status" },
                new { key = "countryOfOriginCode", label = "CountryOfOriginCode" },
                new { key = "productIsActive", label = "ProductIsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
