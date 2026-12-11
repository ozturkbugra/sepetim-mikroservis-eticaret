namespace Sepetim.Entity.Concrete
{
    public class CargoDetail
    {
        public int CargoDetailID { get; set; }
        public string SenderCustomer { get; set; }
        public string RecieverCustomer { get; set; }
        public string Barcode { get; set; }
        public int CargoCompanyID { get; set; }
        public CargoCompany CargoCompany { get; set; }
    }
}
