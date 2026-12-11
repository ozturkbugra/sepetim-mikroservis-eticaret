using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sepetim.Business.Abstract;
using Sepetim.Dto.Dtos.CargoCompanyDtos;
using Sepetim.Entity.Concrete;

namespace Sepetim.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CargoCompanyController : ControllerBase
    {
        private readonly ICargoCompanyService _service;

        public CargoCompanyController(ICargoCompanyService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult CargoCompanyList()
        {
            var result = _service.TGetAll();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult CreateCargoCompany(CreateCargoCompanyDto createCargoCompanyDto)
        {
            CargoCompany cargoCompany = new CargoCompany
            {
                CargoCompanyName = createCargoCompanyDto.CargoCompanyName
            };
            _service.TInsert(cargoCompany);
            return Ok("Kargo şirketi başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult RemoveCargoCompany(int id)
        {
            _service.TDelete(id);
            return Ok("Kargo şirketi başarıyla silindi.");
        }

        [HttpGet("{id}")]
        public IActionResult GetCargoCompanyByID(int id)
        {
            var cargoCompany = _service.TGetById(id);
            return Ok(cargoCompany);
        }

        [HttpPut]
        public IActionResult UpdateCargoCompany(UpdateCargoCompanyDto updateCargoCompanyDto)
        {
            CargoCompany cargoCompany = new CargoCompany
            {
                CargoCompanyID = updateCargoCompanyDto.CargoCompanyID,
                CargoCompanyName = updateCargoCompanyDto.CargoCompanyName
            };
            _service.TUpdate(cargoCompany);
            return Ok("Kargo şirketi başarıyla güncellendi.");
        }
    }
}
