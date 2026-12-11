using Sepetim.DataAccess.Abstract;
using Sepetim.DataAccess.Concrete;
using Sepetim.DataAccess.Repositories;
using Sepetim.Entity.Concrete;

namespace Sepetim.DataAccess.EntityFramework
{
    public class EfCargoOperationDal : GenericRepository<CargoOperation>, ICargoOperationDal
    {
        public EfCargoOperationDal(CargoContext context) : base(context)
        {
        }
    }
}
