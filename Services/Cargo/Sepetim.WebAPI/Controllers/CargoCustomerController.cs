using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sepetim.Business.Abstract;
using Sepetim.Dto.Dtos.CargoCustomerDtos;
using Sepetim.Entity.Concrete;

namespace Sepetim.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CargoCustomerController : ControllerBase
    {
        private readonly ICargoCustomerService _service;

        public CargoCustomerController(ICargoCustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult CargoCustomerList()
        {
            var result = _service.TGetAll();
            return Ok(result);
        }

        [HttpPost]
        public IActionResult CreateCargoCustomer(CreateCargoCustomerDto createCargoCustomerDto)
        {
            CargoCustomer create = new CargoCustomer
            {
                Address = createCargoCustomerDto.Address,
                District = createCargoCustomerDto.District,
                City = createCargoCustomerDto.City,
                Email = createCargoCustomerDto.Email,
                Name = createCargoCustomerDto.Name,
                Phone = createCargoCustomerDto.Phone,
                Surname = createCargoCustomerDto.Surname
            };
            _service.TInsert(create);
            return Ok("Kargo müşteri başarıyla eklendi.");
        }

        [HttpDelete("{id}")]
        public IActionResult RemoveCargoCustomer(int id)
        {
            _service.TDelete(id);
            return Ok("Kargo müşteri başarıyla silindi.");
        }

        [HttpGet("{id}")]
        public IActionResult GetCargoCustomerByID(int id)
        {
            var CargoCustomer = _service.TGetById(id);
            return Ok(CargoCustomer);
        }

        [HttpPut]
        public IActionResult UpdateCargoCustomer(UpdateCargoCustomerDto updateCargoCustomerDto)
        {
            CargoCustomer update = new CargoCustomer
            {
                CargoCustomerID = updateCargoCustomerDto.CargoCustomerID,
                Address = updateCargoCustomerDto.Address,
                District = updateCargoCustomerDto.District,
                City = updateCargoCustomerDto.City,
                Email = updateCargoCustomerDto.Email,
                Name = updateCargoCustomerDto.Name,
                Phone = updateCargoCustomerDto.Phone,
                Surname = updateCargoCustomerDto.Surname
            };
            _service.TUpdate(update);
            return Ok("Kargo müşteri başarıyla güncellendi.");
        }
    }
}
