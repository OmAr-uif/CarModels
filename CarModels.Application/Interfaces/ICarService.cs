using CarModels.Application.Makes;
using CarModels.Application.VehicleTypes;
using CSharpFunctionalExtensions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarModels.Domain.Interfaces
{
    public interface ICarService
    {
        Task<Result<IEnumerable<GetAllMakesDto>>> GetAllMakes(GetAllMakesQuery request);

        Task<Result<IEnumerable<GetVehicleTypesByMakeIdDto>>> GetVehicleTypesByMakeId(GetVehicleTypesByMakeIdQuery request);

        Task<Result<IEnumerable<GetModelsDto>>> GetModels(GetModelsQuery request);
    }
}
