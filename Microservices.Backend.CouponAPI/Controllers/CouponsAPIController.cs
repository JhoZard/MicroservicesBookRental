using AutoMapper;
using Microservices.Backend.CouponAPI.Data;
using Microservices.Backend.CouponAPI.Models;
using Microservices.Backend.CouponAPI.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using static Azure.Core.HttpHeader;

namespace Microservices.Backend.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CouponsAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private ResponseDto _responseDto;
        private readonly IMapper _mapper;
        public CouponsAPIController(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _responseDto = new ResponseDto();
            _mapper = mapper;
        }
        [HttpGet]
        public ResponseDto GetAll()
        {
            try
            {
                List<CouponDto> couponDtoList = new();
                var newCouponDto = new CouponDto();
                IEnumerable<Coupon> couponList = _db.Coupons.ToList();
                //_responseDto.Result = _mapper.Map<IEnumerable<CouponDto>>(couponList);
                if(couponList.Count() > 0)
                {
                    foreach(var coupon in couponList)
                    {
                        newCouponDto.Id = coupon.Id;
                        newCouponDto.CouponCode = coupon.CouponCode;
                        newCouponDto.DiscountAmount = coupon.DiscountAmount;
                        newCouponDto.MinimunAmount = coupon.MinimunAmount;

                        couponDtoList.Add(newCouponDto);
                        newCouponDto = new CouponDto();
                    }
                }
                _responseDto.Result = couponDtoList;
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
                var newCouponDto = new CouponDto();
                Coupon coupon = _db.Coupons.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if ((coupon != null))
                {
                    //var couponDto = _mapper.Map<CouponDto>(coupon);

                    newCouponDto.Id = coupon.Id;
                    newCouponDto.CouponCode = coupon.CouponCode;
                    newCouponDto.DiscountAmount = coupon.DiscountAmount;
                    newCouponDto.MinimunAmount = coupon.MinimunAmount;
                    _responseDto.Result = newCouponDto;
                    _responseDto.Message = $"Cupón {newCouponDto.CouponCode} obtenido correctamente";
                }

            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al obtener el cupón: " + ex.Message;
            }
            return _responseDto;
        }

        [HttpGet]
        [Route("GetByCode/{code}")]
        public ResponseDto GetByCode(string code)
        {
            try
            {
                var newCouponDto = new CouponDto();
                Coupon coupon = _db.Coupons.FirstOrDefault(x => x.CouponCode == code && !x.IsDeleted);
                if ((coupon != null))
                {
                    newCouponDto.Id = coupon.Id;
                    newCouponDto.CouponCode = coupon.CouponCode;
                    newCouponDto.DiscountAmount = coupon.DiscountAmount;
                    newCouponDto.MinimunAmount = coupon.MinimunAmount;
                    // var couponDto = _mapper.Map<CouponDto>(coupon);
                    _responseDto.Result = newCouponDto;
                    _responseDto.Message = $"Cupón {newCouponDto.CouponCode} obtenido correctamente";
                }
            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al obtener el cupón: " + ex.Message;
            }
            return _responseDto;
        }
        [HttpPost]
        [Authorize(Roles ="Admin")]
        public ResponseDto Post([FromBody] CouponDto couponDto)
        {
            try
            {
                var newCoupon = new Coupon();
                if(couponDto != null)
                {
                    newCoupon.CouponCode = couponDto.CouponCode;
                    newCoupon.DiscountAmount = couponDto.DiscountAmount;
                    newCoupon.MinimunAmount = couponDto.MinimunAmount;
                    newCoupon.IsDeleted = false;

                    _db.Coupons.Add(newCoupon);
                    _db.SaveChanges();
                    _responseDto.Result = newCoupon.Id;
                    _responseDto.Message = $"Cupón {newCoupon.CouponCode} creado correctamente";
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
        public ResponseDto Put([FromBody] CouponDto couponDto)
        {
            try
            {
                var newCoupon = new Coupon();
                Coupon coupon = _db.Coupons.FirstOrDefault(x => x.Id == couponDto.Id && !x.IsDeleted);
                if (coupon != null)
                {
                    coupon.CouponCode = couponDto.CouponCode;
                    coupon.DiscountAmount = couponDto.DiscountAmount;
                    coupon.MinimunAmount = couponDto.MinimunAmount;
                    coupon.IsDeleted = false;

                    _db.Coupons.Update(coupon);
                    _db.SaveChanges();
                    _responseDto.Result = couponDto.Id;
                    _responseDto.Message = $"Cupón {couponDto.CouponCode} actualizado correctamente";
                }
                else
                {
                    _responseDto.Result = null;
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"No se encontro el cupon ingresado";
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
                Coupon coupon = _db.Coupons.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
                if (coupon != null)
                {
                    coupon.IsDeleted = true;


                    _db.Coupons.Update(coupon);
                    _db.SaveChanges();
                    _responseDto.Result = true;
                    _responseDto.Message = $"Cupón {coupon.CouponCode} eliminado correctamente";
                }
                else
                {
                    _responseDto.Result = null;
                    _responseDto.IsSuccess = false;
                    _responseDto.Message = $"No se encontro el cupon ingresado";
                }
            }
            catch (Exception ex)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Error al eliminar el cupón: " + ex.Message;
            }
            return _responseDto;
        }
    }
}
