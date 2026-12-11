namespace Sepetim.Dto.Dtos.CargoDetailDtos
{
    public class UpdateCargoDetailDto
    {
        public int CargoDetailID { get; set; }
        public string SenderCustomer { get; set; }
        public string RecieverCustomer { get; set; }
        public string Barcode { get; set; }
        public int CargoCompanyID { get; set; }
    }
}
