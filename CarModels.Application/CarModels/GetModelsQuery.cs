using CarModels.Domain.Interfaces;
using CSharpFunctionalExtensions;
using MediatR;

public class GetModelsQuery : IRequest<Result<IEnumerable<GetModelsDto>>>
{
    public int MakeId { get; set; }
    public int Year { get; set; }
    public string? VehicleType { get; set; }

    public class GetModelsQueryHandler(ICarService _service)
        : IRequestHandler<GetModelsQuery, Result<IEnumerable<GetModelsDto>>>
    {
        public async Task<Result<IEnumerable<GetModelsDto>>> Handle(
            GetModelsQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetModels(request);
        }
    }
}

public class GetModelsDto
{
    public int Make_ID { get; set; }
    public string Make_Name { get; set; }
    public int Model_ID { get; set; }
    public string Model_Name { get; set; }
    public string VehicleTypeName { get; set; }
}


