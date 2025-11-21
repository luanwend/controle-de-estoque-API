using LuanCaseApi.Application.Models;
using LuanCaseApi.Application.Services.Interfaces;
using LuanCaseApi.Domain.Entities;
using LuanCaseApi.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LuanCaseApi.Controller
{
    [ApiController]
    [Route("[controller]")]
    //[Authorize("Bearer")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        [Route("get")]
        public async Task<IActionResult> GetAsync()
        {
            return new ResponseHelper().CreateResponse(await _productService.GetAsync());
        }

        [HttpPost]
        [Route("post")]
        public async Task<IActionResult> CreateProduct(ProductModel product)
        {
            return new ResponseHelper().CreateResponse(await _productService.CreateProduct(product));
        }

        [HttpPut]
        [Route("edit")]
        public async Task<IActionResult> UpdateProduct(ProductModel product)
        {
            return new ResponseHelper().CreateResponse(await _productService.UpdateProduct(product));
        }

        [HttpDelete]
        [Route("delete")]
        public async Task<IActionResult> DeleteProduct(Guid Id, string userId)
        {
            return new ResponseHelper().CreateResponse(await _productService.DeleteProduct(Id, userId));
        }

        [HttpGet]
        [Route("getbyid")]
        public async Task<IActionResult> GetProductById([FromQuery]Guid id)
        {
            return new ResponseHelper().CreateResponse(await _productService.GetProductById(id));
        }
        [HttpGet]
        [Route("getbyname")]
        public async Task<IActionResult> GetProductByName(string name)
        {
            return new ResponseHelper().CreateResponse(await _productService.GetProductByName(name));
        }

        [HttpGet]
        [Route("getproducts")]
        public async Task<IActionResult> GetProducts(int skip, int take, string? search)
        {
            return new ResponseHelper().CreateResponse(await _productService.GetProducts(skip,take,search));
        }


    }
}
