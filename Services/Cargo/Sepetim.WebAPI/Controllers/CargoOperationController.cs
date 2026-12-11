using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sepetim.Business.Abstract;
using Sepetim.Dto.Dtos.CargoOperationDtos;
using Sepetim.Entity.Concrete;

namespace Sepetim.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CargoOperationController : ControllerBase
    {
        private readonly ICargoOperationService _service;

        public CargoOperationController(ICargoOperationService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult CargoOperationList()
        {
            var result = _service.TGetAll();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult CreateCargoOperation(CreateCargoOperationDto createCargoOperationDto)
        {
            CargoOperation CargoOperation = new CargoOperation
            {
               Barcode = createCargoOperationDto.Barcode,
               Description = createCargoOperationDto.Description,
               OperationDate = createCargoOperationDto.OperationDate   
            };
            _service.TInsert(CargoOperation);
            return Ok("Kargo şirketi başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult RemoveCargoOperation(int id)
        {
            _service.TDelete(id);
            return Ok("Kargo şirketi başarıyla silindi.");
        }

        [HttpGet("{id}")]
        public IActionResult GetCargoOperationByID(int id)
        {
            var CargoOperation = _service.TGetById(id);
            return Ok(CargoOperation);
        }

        [HttpPut]
        public IActionResult UpdateCargoOperation(UpdateCargoOperationDto updateCargoOperationDto)
        {
            CargoOperation CargoOperation = new CargoOperation
            {
                CargoOperationID = updateCargoOperationDto.CargoOperationID,
                Barcode = updateCargoOperationDto.Barcode,
                Description = updateCargoOperationDto.Description,
                OperationDate = updateCargoOperationDto.OperationDate
            };
            _service.TUpdate(CargoOperation);
            return Ok("Kargo şirketi başarıyla güncellendi.");
        }
    }
}
