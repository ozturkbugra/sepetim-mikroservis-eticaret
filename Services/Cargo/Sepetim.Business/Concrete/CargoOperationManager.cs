using Sepetim.Business.Abstract;
using Sepetim.DataAccess.Abstract;
using Sepetim.Entity.Concrete;

namespace Sepetim.Business.Concrete
{
    public class CargoOperationManager : ICargoOperationService
    {
        private readonly ICargoOperationDal _CargoOperationDal;

        public CargoOperationManager(ICargoOperationDal CargoOperationDal)
        {
            _CargoOperationDal = CargoOperationDal;
        }

        public void TDelete(int id)
        {
            _CargoOperationDal.Delete(id);
        }

        public List<CargoOperation> TGetAll()
        {
            return _CargoOperationDal.GetAll();
        }

        public CargoOperation TGetById(int id)
        {
            return _CargoOperationDal.GetById(id);
        }

        public void TInsert(CargoOperation entity)
        {
            _CargoOperationDal.Insert(entity);
        }

        public void TUpdate(CargoOperation entity)
        {
            _CargoOperationDal.Update(entity);
        }
    }
}
