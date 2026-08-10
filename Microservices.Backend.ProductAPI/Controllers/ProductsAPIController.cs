using AutoMapper;
using Microservices.Backend.ProductAPI.Data;
using Microservices.Backend.ProductAPI.Models;
using Microservices.Backend.ProductAPI.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using static Azure.Core.HttpHeader;

namespace Microservices.Backend.ProductAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class ProductsAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private ResponseDto _responseDto;
        public ProductsAPIController(ApplicationDbContext db)
        {
            _db = db;
            _responseDto = new ResponseDto();
        }
        [HttpGet]
        public ResponseDto GetAll()
        {
            try
            {
                List<ProductDto> productDtoList = new();
                var newProductDto = new ProductDto();
                IEnumerable<Product> productList = _db.Products.ToList();
                //_responseDto.Result = _mapper.Map<IEnumerable<CouponDto>>(couponList);
                if (productList.Count() > 0)
                {
                    foreach (var product in productList)
                    {
                        newProductDto.Id = product.Id;
                        newProductDto.Name = product.Name;
                        newProductDto.Author = product.Author;
                        newProductDto.Price = product.Price;
                        newProductDto.Description = product.Description;
                        newProductDto.Category = product.Category;
                        newProductDto.Stock = product.Stock;
                        newProductDto.CanRental = product.CanRental;

                        productDtoList.Add(newProductDto);
                        newProductDto = new ProductDto();
                    }
                }
                _responseDto.Result = productDtoList;
                _responseDto.Message = "Cupones obtenidos correctamente";
            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al obtener los cupones: " + ex.Message;
            }
            return _responseDto;
        }

        [HttpGet]
        [Route("{id:int}")]
        public ResponseDto GetById(int id)
        {
            try
            {
                var newProductDto = new ProductDto();
                Product product = _db.Products.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if ((product != null))
                {
                    //var couponDto = _mapper.Map<CouponDto>(coupon);

                    newProductDto.Id = product.Id;
                    newProductDto.Name = product.Name;
                    newProductDto.Author = product.Author;
                    newProductDto.Price = product.Price;
                    newProductDto.Description = product.Description;
                    newProductDto.Category = product.Category;
                    newProductDto.Stock = product.Stock;
                    newProductDto.CanRental = product.CanRental;
                    _responseDto.Result = newProductDto;
                    _responseDto.Message = $"Libro {newProductDto.Name} obtenido correctamente";
                }

            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al obtener el libro: " + ex.Message;
            }
            return _responseDto;
        }

        [HttpGet]
        [Route("GetByAuthor/{name}")]
        public ResponseDto GetByName(string name)
        {
            try
            {
                var newProductDto = new ProductDto();
                Product product = _db.Products.FirstOrDefault(x => x.Name == name && !x.IsDeleted);
                if ((product != null))
                {
                    newProductDto.Id = product.Id;
                    newProductDto.Name = product.Name;
                    newProductDto.Author = product.Author;
                    newProductDto.Price = product.Price;
                    newProductDto.Description = product.Description;
                    newProductDto.Category = product.Category;
                    newProductDto.Stock = product.Stock;
                    newProductDto.CanRental = product.CanRental;
                    // var couponDto = _mapper.Map<CouponDto>(coupon);
                    _responseDto.Result = newProductDto;
                    _responseDto.Message = $"Libro por autor {newProductDto.Author} obtenido correctamente";
                }
            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al obtener el libro: " + ex.Message;
            }
            return _responseDto;
        }
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public ResponseDto Post([FromBody] ProductDto productDto)
        {
            try
            {
                var newProduct = new Product();
                if (productDto != null)
                {
                    newProduct.Name = productDto.Name;
                    newProduct.Author = productDto.Author;
                    newProduct.Price = productDto.Price;
                    newProduct.Description = productDto.Description;
                    newProduct.Category = productDto.Category;
                    newProduct.Stock = productDto.Stock;
                    newProduct.CanRental = productDto.CanRental;
                    newProduct.IsDeleted = false;

                    _db.Products.Add(newProduct);
                    _db.SaveChanges();
                    _responseDto.Result = newProduct.Id;
                    _responseDto.Message = $"Libro {newProduct.Name} añadido correctamente";
                }
                else
                {
                    _responseDto.Result = null;
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"El cupon ingresado no es valido";
                }
            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al obtener el cupón: " + ex.Message;
            }
            return _responseDto;
        }
        [HttpPut]
        public ResponseDto Put([FromBody] ProductDto productDto)
        {
            try
            {
                var newProduct = new Product();
                Product product = _db.Products.FirstOrDefault(x => x.Id == productDto.Id && !x.IsDeleted);
                if (product != null)
                {
                    product.Name = productDto.Name;
                    product.Author = productDto.Author;
                    product.Price = productDto.Price;
                    product.Description = productDto.Description;
                    product.Category = productDto.Category;
                    product.Stock = productDto.Stock;
                    product.CanRental = productDto.CanRental;
                    product.IsDeleted = false;

                    _db.Products.Update(product);
                    _db.SaveChanges();
                    _responseDto.Result = productDto.Id;
                    _responseDto.Message = $"Libro {productDto.Name} actualizado correctamente";
                }
                else
                {
                    _responseDto.Result = null;
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"No se encontro el libro ingresado";
                }
            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al actualizar el cupón: " + ex.Message;
            }
            return _responseDto;
        }

        [HttpDelete]
        [Route("{id:int}")]
        public ResponseDto Delete(int id)
        {
            try
            {
                Product product = _db.Products.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (product != null)
                {
                    product.IsDeleted = true;


                    _db.Products.Update(product);
                    _db.SaveChanges();
                    _responseDto.Result = true;
                    _responseDto.Message = $"Libro {product.Name} eliminado correctamente";
                }
                else
                {
                    _responseDto.Result = null;
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"No se encontro el libro ingresado";
                }
            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al eliminar el libro: " + ex.Message;
            }
            return _responseDto;
        }
    }
}
