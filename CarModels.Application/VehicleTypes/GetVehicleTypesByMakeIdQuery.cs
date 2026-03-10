using CarModels.Domain.Interfaces;
using CSharpFunctionalExtensions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarModels.Application.VehicleTypes
{
    public class GetVehicleTypesByMakeIdQuery
     : IRequest<Result<IEnumerable<GetVehicleTypesByMakeIdDto>>>
    {
        public int MakeId { get; set; }

        public class GetVehicleTypesByMakeIdQueryHandler(ICarService _service)
            : IRequestHandler<GetVehicleTypesByMakeIdQuery,
                              Result<IEnumerable<GetVehicleTypesByMakeIdDto>>>
        {
            public async Task<Result<IEnumerable<GetVehicleTypesByMakeIdDto>>> Handle(GetVehicleTypesByMakeIdQuery request, CancellationToken cancellationToken)
            {
                return await _service.GetVehicleTypesByMakeId(request);
            }
        }
    }

    public class GetVehicleTypesByMakeIdDto
    {
        public int VehicleTypeId { get; set; }
        public string VehicleTypeName { get; set; }
    }

}
