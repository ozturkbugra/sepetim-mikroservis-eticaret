using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sepetim.Business.Abstract;
using Sepetim.Dto.Dtos.CargoDetailDtos;
using Sepetim.Entity.Concrete;

namespace Sepetim.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CargoDetailController : ControllerBase
    {
        private readonly ICargoDetailService _service;

        public CargoDetailController(ICargoDetailService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult CargoDetailList()
        {
            var result = _service.TGetAll();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult CreateCargoDetail(CreateCargoDetailDto createCargoDetailDto)
        {
            CargoDetail CargoDetail = new CargoDetail
            {
                Barcode = createCargoDetailDto.Barcode,
                CargoCompanyID = createCargoDetailDto.CargoCompanyID,
                RecieverCustomer = createCargoDetailDto.RecieverCustomer,
                SenderCustomer = createCargoDetailDto.SenderCustomer
            };
            _service.TInsert(CargoDetail);
            return Ok("Kargo şirketi başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult RemoveCargoDetail(int id)
        {
            _service.TDelete(id);
            return Ok("Kargo şirketi başarıyla silindi.");
        }

        [HttpGet("{id}")]
        public IActionResult GetCargoDetailByID(int id)
        {
            var CargoDetail = _service.TGetById(id);
            return Ok(CargoDetail);
        }

        [HttpPut]
        public IActionResult UpdateCargoDetail(UpdateCargoDetailDto updateCargoDetailDto)
        {
            CargoDetail CargoDetail = new CargoDetail
            {
                CargoDetailID = updateCargoDetailDto.CargoDetailID,
                Barcode = updateCargoDetailDto.Barcode,
                CargoCompanyID = updateCargoDetailDto.CargoCompanyID,
                RecieverCustomer = updateCargoDetailDto.RecieverCustomer,
                SenderCustomer = updateCargoDetailDto.SenderCustomer
            };
            _service.TUpdate(CargoDetail);
            return Ok("Kargo şirketi başarıyla güncellendi.");
        }
    }
}
