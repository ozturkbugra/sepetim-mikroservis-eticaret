using Sepetim.DataAccess.Abstract;
using Sepetim.DataAccess.Concrete;
using Sepetim.DataAccess.Repositories;
using Sepetim.Entity.Concrete;

namespace Sepetim.DataAccess.EntityFramework
{
    public class EfCargoCompanyDal : GenericRepository<CargoCompany>, ICargoCompanyDal
    {
        public EfCargoCompanyDal(CargoContext context): base(context)
        {
        }

    }
}
