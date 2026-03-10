using CarModels.Domain.Interfaces;
using CSharpFunctionalExtensions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarModels.Application.Makes
{
    public class GetAllMakesQuery : IRequest<Result<IEnumerable<GetAllMakesDto>>>
    {
        public class GetAllMakesQueryHandler(ICarService _service)
            : IRequestHandler<GetAllMakesQuery, Result<IEnumerable<GetAllMakesDto>>>
        {
            public async Task<Result<IEnumerable<GetAllMakesDto>>> Handle(GetAllMakesQuery request, CancellationToken cancellationToken)
            {
                var result = await _service.GetAllMakes(request);
                return result;

            }
        }
    }

    public class GetAllMakesDto
    {
        public int MakeId { get; set; }
        public string MakeName { get; set; }
    }

}
