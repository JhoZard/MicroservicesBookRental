using Microservices.FrontEnd.Web.Models;
using Microservices.FrontEnd.Web.Models.CouponDto;
using Microservices.FrontEnd.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Microservices.FrontEnd.Web.Controllers
{
    public class CouponsController : Controller
    {
        private readonly ICouponService _couponService;

        public CouponsController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        [HttpGet]
        public async Task<IActionResult> CouponIndex()
        {
            List<CouponDto> ListCoupons = new();
            ResponseDto? responseDto = await _couponService.GetAllCouponAsync();
            if (responseDto != null && responseDto.IsSuccess) {
                ListCoupons = JsonConvert.DeserializeObject<List<CouponDto>>(Convert.ToString(responseDto.Result)!);
            }
            else
            {
                TempData["error"] = responseDto?.Message;
            }
            return View(ListCoupons);
        }
        [HttpGet]
        public async Task<IActionResult> CouponCreate()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CouponPost(CouponDto couponDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto? responseDto = await _couponService.CreateCouponAsync(couponDto);
                if (responseDto != null && responseDto.IsSuccess)
                {

                    return RedirectToAction(nameof(CouponIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message;
                }
            }
            return View("CouponCreate", couponDto);
        }
        [HttpGet]
        public async Task<IActionResult> CouponEdit(int couponId)
            {
            CouponDto couponDto = new();
            ResponseDto? responseDto = await _couponService.GetCouponByIdAsync(couponId);
            if (responseDto != null && responseDto.IsSuccess)
            {

                couponDto = JsonConvert.DeserializeObject<CouponDto>(Convert.ToString(responseDto.Result)!);
                return View(couponDto);
            }
            else
            {
                TempData["error"] = responseDto?.Message;
                return RedirectToAction(nameof(CouponIndex));
            }
        }

        [HttpPost]
        public async Task<IActionResult> CouponUpdate(CouponDto couponDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto? responseDto = await _couponService.UpdateCouponAsync(couponDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    return RedirectToAction(nameof(CouponIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message;
                }
            }
            return View("CouponEdit", couponDto);
        }


        [HttpPost]
        public async Task<IActionResult> CouponDelete(int couponId)
        {
            ResponseDto? responseDto = await _couponService.DeleteCouponAsync(couponId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                return RedirectToAction(nameof(CouponIndex));
            }
            else
            {
                TempData["error"] = responseDto?.Message;
                return RedirectToAction(nameof(CouponIndex));
            }
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}
