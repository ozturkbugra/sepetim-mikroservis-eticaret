namespace Sepetim.Dto.Dtos.CargoDetailDtos
{
    public class CreateCargoDetailDto
    {
        public string SenderCustomer { get; set; }
        public string RecieverCustomer { get; set; }
        public string Barcode { get; set; }
        public int CargoCompanyID { get; set; }
    }
}
