using Microservices.FrontEnd.Web.Models;
using Microservices.FrontEnd.Web.Models.ProductDto;
using Microservices.FrontEnd.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Microservices.FrontEnd.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> ProductIndex()
        {
            List<ProductDto> ListProducts = new();
            ResponseDto? responseDto = await _productService.GetAllProductAsync();
            if (responseDto != null && responseDto.IsSuccess)
            {
                ListProducts = JsonConvert.DeserializeObject<List<ProductDto>>(Convert.ToString(responseDto.Result)!);
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return View(ListProducts);
        }

        [HttpGet]
        public async Task<IActionResult> ProductCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ProductPost(ProductDto productDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto? responseDto = await _productService.CreateProductAsync(productDto);
                if (responseDto != null && responseDto.IsSuccess)
                {

                    return RedirectToAction(nameof(ProductIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message;
                }
            }
            return View("ProductCreate", productDto);
        }

        [HttpGet]
        public async Task<IActionResult> ProductEdit(int productId)
        {
           ProductDto productDto = new();
            ResponseDto? responseDto = await _productService.GetProductByIdAsync(productId);
            if (responseDto != null && responseDto.IsSuccess)
            {

                productDto = JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(responseDto.Result)!);
                return View(productDto);
            }
            else
            {
                TempData["error"] = responseDto?.Message;
                return RedirectToAction(nameof(ProductIndex));
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProductUpdate(ProductDto productDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto? responseDto = await _productService.UpdateProductAsync(productDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    return RedirectToAction(nameof(ProductIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message;
                }
            }
            return View("ProductEdit", productDto);
        }

        [HttpPost]
        public async Task<IActionResult> ProductDelete(int productId)
        {
            ResponseDto? responseDto = await _productService.DeleteProductAsync(productId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                return RedirectToAction(nameof(ProductIndex));
            }
            else
            {
                TempData["error"] = responseDto?.Message;
                return RedirectToAction(nameof(ProductIndex));
            }
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}

