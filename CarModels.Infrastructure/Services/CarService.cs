
using CarModels.Application.Makes;
using CarModels.Application.VehicleTypes;
using CarModels.Domain.Interfaces;
using CarModels.Infrastructure.Dtos;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CarModels.Infrastructure.Services
{
    public class CarService(IHttpClientFactory _httpClientFactory, IMemoryCache _cache) : ICarService
    {
        private const string BaseUrl = "https://vpic.nhtsa.dot.gov/api/vehicles";
        private const string AllMakesCacheKey = "AllMakes";

        public async Task<Result<IEnumerable<GetAllMakesDto>>>
            GetAllMakes(GetAllMakesQuery request)
        {
            if (_cache.TryGetValue(AllMakesCacheKey, out IEnumerable<GetAllMakesDto>? cached) && cached != null)
                return Result.Success(cached);

            var client = _httpClientFactory.CreateClient("CarApi");
            var response = await client.GetAsync($"{BaseUrl}/getallmakes?format=json");

            if (!response.IsSuccessStatusCode)
                return Result.Failure<IEnumerable<GetAllMakesDto>>("Failed to reach NHTSA API.");

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<MakeResponseDto>(json);

            if (data == null || data.Results == null)
                return Result.Failure<IEnumerable<GetAllMakesDto>>("No makes found.");

            var result = data.Results.Select(r => new GetAllMakesDto
            {
                MakeId = r.Make_ID,
                MakeName = r.Make_Name
            }).ToList();

            _cache.Set(AllMakesCacheKey, (IEnumerable<GetAllMakesDto>)result, TimeSpan.FromHours(24));

            return Result.Success((IEnumerable<GetAllMakesDto>)result);
        }

        public async Task<Result<IEnumerable<GetVehicleTypesByMakeIdDto>>>
            GetVehicleTypesByMakeId(GetVehicleTypesByMakeIdQuery request)
        {
            var client = _httpClientFactory.CreateClient("CarApi");
            var url = $"{BaseUrl}/GetVehicleTypesForMakeId/{request.MakeId}?format=json";
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return Result.Failure<IEnumerable<GetVehicleTypesByMakeIdDto>>("Failed to reach CarApi.");

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<VehicleTypesResponseDto>(json);

            if (data == null || !data.Results.Any())
                return Result.Failure<IEnumerable<GetVehicleTypesByMakeIdDto>>("No vehicle types found for this make.");

            var result = data.Results.Select(r => new GetVehicleTypesByMakeIdDto
            {
                VehicleTypeId = r.VehicleTypeId,
                VehicleTypeName = r.VehicleTypeName
            });

            return Result.Success(result);
        }


        public async Task<Result<IEnumerable<GetModelsDto>>>
            GetModels(GetModelsQuery request)
        {
            var client = _httpClientFactory.CreateClient("CarApi");
            var url = string.IsNullOrWhiteSpace(request.VehicleType)
                ? $"{BaseUrl}/GetModelsForMakeIdYear/makeId/{request.MakeId}/modelyear/{request.Year}?format=json"
                : $"{BaseUrl}/GetModelsForMakeIdYear/makeId/{request.MakeId}/modelyear/{request.Year}/vehicletype/{Uri.EscapeDataString(request.VehicleType)}?format=json";
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return Result.Failure<IEnumerable<GetModelsDto>>("Failed to reach CarApi");

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<ModelsResponseDto>(json);

            if (data == null || !data.Results.Any())
                return Result.Failure<IEnumerable<GetModelsDto>>("No models found for the selected criteria.");

            var models = data.Results.Select(r => new GetModelsDto
            {
                Make_ID = r.Make_ID,
                Make_Name = r.Make_Name,
                Model_ID = r.Model_ID,
                Model_Name = r.Model_Name,
                VehicleTypeName = r.VehicleTypeName
            });

            if (!string.IsNullOrWhiteSpace(request.VehicleType))
            {
                models = models.Where(m =>
                    m.VehicleTypeName != null &&
                    m.VehicleTypeName.Contains(
                        request.VehicleType, StringComparison.OrdinalIgnoreCase));
            }

            return Result.Success(models);
        }
    }

}
