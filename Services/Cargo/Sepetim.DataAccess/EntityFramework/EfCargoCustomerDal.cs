using Sepetim.DataAccess.Abstract;
using Sepetim.DataAccess.Concrete;
using Sepetim.DataAccess.Repositories;
using Sepetim.Entity.Concrete;

namespace Sepetim.DataAccess.EntityFramework
{
    public class EfCargoCustomerDal : GenericRepository<CargoCustomer>, ICargoCustomerDal
    {
        public EfCargoCustomerDal(CargoContext context): base(context)
        {
        }
    }
}
