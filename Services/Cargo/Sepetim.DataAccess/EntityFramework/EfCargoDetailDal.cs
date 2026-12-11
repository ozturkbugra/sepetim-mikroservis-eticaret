using Sepetim.DataAccess.Abstract;
using Sepetim.DataAccess.Concrete;
using Sepetim.DataAccess.Repositories;
using Sepetim.Entity.Concrete;

namespace Sepetim.DataAccess.EntityFramework
{
    public class EfCargoDetailDal : GenericRepository<CargoDetail>, ICargoDetailDal
    {
        public EfCargoDetailDal(CargoContext context): base(context)
        {
        }
    }
}
