using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Application.Services
{
    public class CityMappingService : ICityMappingService
    {
        private readonly ICityMappingRepository _cityMappingRepository;

        public CityMappingService(ICityMappingRepository cityMappingRepository)
        {
            _cityMappingRepository = cityMappingRepository;
        }

        public async Task<ServiceResponse<IEnumerable<CityMappingDto>>> GetAllCityMappingsAsync()
        {
            try
            {
                var cityMappings = await _cityMappingRepository.GetAllCityMappingsAsync();

                var cityMappingDtos = cityMappings.Select(c => new CityMappingDto
                {
                    Id = c.Id,
                    CityCode = c.CityCode,
                    CityName = c.CityName,
                    Country = c.Country,
                    Province = c.Province,
                    Suburb = c.Suburb,
                    IsActive = c.IsActive
                }).ToList();

                return ServiceResponse<IEnumerable<CityMappingDto>>.SuccessResponse(cityMappingDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<CityMappingDto>>.FailureResponse(
                    "Error retrieving city mappings",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<CityMappingDetailDto>> GetCityMappingByIdAsync(int id)
        {
            try
            {
                var cityMapping = await _cityMappingRepository.GetCityMappingByIdAsync(id);

                if (cityMapping == null)
                {
                    return ServiceResponse<CityMappingDetailDto>.FailureResponse($"City mapping with ID {id} not found.");
                }

                var cityMappingDto = MapToCityMappingDetailDto(cityMapping);

                return ServiceResponse<CityMappingDetailDto>.SuccessResponse(cityMappingDto);
            }
            catch (Exception ex)
            {
                return ServiceResponse<CityMappingDetailDto>.FailureResponse(
                    "Error retrieving city mapping",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<CityMappingDto>> GetCityMappingByCodeAsync(string cityCode)
        {
            try
            {
                var cityMapping = await _cityMappingRepository.GetCityMappingByCodeAsync(cityCode);

                if (cityMapping == null)
                {
                    return ServiceResponse<CityMappingDto>.FailureResponse($"City mapping with code '{cityCode}' not found.");
                }

                var cityMappingDto = MapToCityMappingDto(cityMapping);

                return ServiceResponse<CityMappingDto>.SuccessResponse(cityMappingDto);
            }
            catch (Exception ex)
            {
                return ServiceResponse<CityMappingDto>.FailureResponse(
                    "Error retrieving city mapping",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<CityMappingDto>>> GetCityMappingsByCountryAsync(string country)
        {
            try
            {
                var cityMappings = await _cityMappingRepository.GetCityMappingsByCountryAsync(country);

                var cityMappingDtos = cityMappings.Select(c => new CityMappingDto
                {
                    Id = c.Id,
                    CityCode = c.CityCode,
                    CityName = c.CityName,
                    Country = c.Country,
                    Province = c.Province,
                    Suburb = c.Suburb,
                    IsActive = c.IsActive
                }).ToList();

                return ServiceResponse<IEnumerable<CityMappingDto>>.SuccessResponse(cityMappingDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<CityMappingDto>>.FailureResponse(
                    "Error retrieving city mappings by country",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<CityMappingDto>>> SearchCityMappingsAsync(string? cityCode, string? cityName, string? country)
        {
            try
            {
                var cityMappings = await _cityMappingRepository.SearchCityMappingsAsync(cityCode, cityName, country);

                var cityMappingDtos = cityMappings.Select(c => new CityMappingDto
                {
                    Id = c.Id,
                    CityCode = c.CityCode,
                    CityName = c.CityName,
                    Country = c.Country,
                    Province = c.Province,
                    Suburb = c.Suburb,
                    IsActive = c.IsActive
                }).ToList();

                return ServiceResponse<IEnumerable<CityMappingDto>>.SuccessResponse(cityMappingDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<CityMappingDto>>.FailureResponse(
                    "Error searching city mappings",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<CityMappingDto>>> GetActiveCityMappingsAsync()
        {
            try
            {
                var cityMappings = await _cityMappingRepository.GetActiveCityMappingsAsync();

                var cityMappingDtos = cityMappings.Select(c => new CityMappingDto
                {
                    Id = c.Id,
                    CityCode = c.CityCode,
                    CityName = c.CityName,
                    Country = c.Country,
                    Province = c.Province,
                    Suburb = c.Suburb,
                    IsActive = c.IsActive
                }).ToList();

                return ServiceResponse<IEnumerable<CityMappingDto>>.SuccessResponse(cityMappingDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<CityMappingDto>>.FailureResponse(
                    "Error retrieving active city mappings",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<CityMappingDto>> CreateCityMappingAsync(CreateCityMappingDto createCityMappingDto)
        {
            try
            {
                // Check if city code already exists
                var cityCodeExists = await _cityMappingRepository.CityCodeExistsAsync(createCityMappingDto.CityCode);
                if (cityCodeExists)
                {
                    return ServiceResponse<CityMappingDto>.FailureResponse(
                        $"City mapping with code '{createCityMappingDto.CityCode}' already exists."
                    );
                }

                var cityMapping = new CityMapping
                {
                    CityCode = createCityMappingDto.CityCode,
                    CityName = createCityMappingDto.CityName,
                    Country = createCityMappingDto.Country,
                    Province = createCityMappingDto.Province,
                    Suburb = createCityMappingDto.Suburb,
                    IsActive = createCityMappingDto.IsActive
                };

                var createdCityMapping = await _cityMappingRepository.CreateCityMappingAsync(cityMapping);

                var cityMappingDto = MapToCityMappingDto(createdCityMapping);

                return ServiceResponse<CityMappingDto>.SuccessResponse(cityMappingDto, "City mapping created successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<CityMappingDto>.FailureResponse(
                    "Error creating city mapping",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<CityMappingDto>> UpdateCityMappingAsync(int id, UpdateCityMappingDto updateCityMappingDto)
        {
            try
            {
                var cityMapping = await _cityMappingRepository.GetCityMappingByIdAsync(id);
                if (cityMapping == null)
                {
                    return ServiceResponse<CityMappingDto>.FailureResponse($"City mapping with ID {id} not found.");
                }

                // Check if city code is being changed and if it conflicts
                if (cityMapping.CityCode != updateCityMappingDto.CityCode)
                {
                    var cityCodeExists = await _cityMappingRepository.CityCodeExistsAsync(updateCityMappingDto.CityCode, id);
                    if (cityCodeExists)
                    {
                        return ServiceResponse<CityMappingDto>.FailureResponse(
                            $"City code '{updateCityMappingDto.CityCode}' is already in use."
                        );
                    }
                }

                cityMapping.CityCode = updateCityMappingDto.CityCode;
                cityMapping.CityName = updateCityMappingDto.CityName;
                cityMapping.Country = updateCityMappingDto.Country;
                cityMapping.Province = updateCityMappingDto.Province;
                cityMapping.Suburb = updateCityMappingDto.Suburb;
                cityMapping.IsActive = updateCityMappingDto.IsActive;

                var updatedCityMapping = await _cityMappingRepository.UpdateCityMappingAsync(cityMapping);

                var cityMappingDto = MapToCityMappingDto(updatedCityMapping);

                return ServiceResponse<CityMappingDto>.SuccessResponse(cityMappingDto, "City mapping updated successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<CityMappingDto>.FailureResponse(
                    "Error updating city mapping",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<bool>> DeleteCityMappingAsync(int id)
        {
            try
            {
                var cityMapping = await _cityMappingRepository.GetCityMappingByIdAsync(id);
                if (cityMapping == null)
                {
                    return ServiceResponse<bool>.FailureResponse($"City mapping with ID {id} not found.");
                }

                var result = await _cityMappingRepository.DeleteCityMappingAsync(id);

                if (result)
                {
                    return ServiceResponse<bool>.SuccessResponse(true, $"City mapping '{cityMapping.CityName}' deleted successfully.");
                }

                return ServiceResponse<bool>.FailureResponse("Failed to delete city mapping.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.FailureResponse(
                    "Error deleting city mapping",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<bool>> RestoreCityMappingAsync(int id)
        {
            try
            {
                var result = await _cityMappingRepository.RestoreCityMappingAsync(id);

                if (result)
                {
                    return ServiceResponse<bool>.SuccessResponse(true, "City mapping restored successfully.");
                }

                return ServiceResponse<bool>.FailureResponse("Failed to restore city mapping. It may not exist or is not deleted.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.FailureResponse(
                    "Error restoring city mapping",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<bool>> ToggleCityMappingStatusAsync(int id, bool isActive)
        {
            try
            {
                var result = await _cityMappingRepository.ToggleCityMappingStatusAsync(id, isActive);

                if (result)
                {
                    var status = isActive ? "activated" : "deactivated";
                    return ServiceResponse<bool>.SuccessResponse(true, $"City mapping {status} successfully.");
                }

                return ServiceResponse<bool>.FailureResponse("Failed to toggle city mapping status. It may not exist or is deleted.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.FailureResponse(
                    "Error toggling city mapping status",
                    new List<string> { ex.Message }
                );
            }
        }

        private CityMappingDto MapToCityMappingDto(CityMapping cityMapping)
        {
            return new CityMappingDto
            {
                Id = cityMapping.Id,
                CityCode = cityMapping.CityCode,
                CityName = cityMapping.CityName,
                Country = cityMapping.Country,
                Province = cityMapping.Province,
                Suburb = cityMapping.Suburb,
                IsActive = cityMapping.IsActive
            };
        }

        private CityMappingDetailDto MapToCityMappingDetailDto(CityMapping cityMapping)
        {
            return new CityMappingDetailDto
            {
                Id = cityMapping.Id,
                CityCode = cityMapping.CityCode,
                CityName = cityMapping.CityName,
                Country = cityMapping.Country,
                Province = cityMapping.Province,
                Suburb = cityMapping.Suburb,
                IsActive = cityMapping.IsActive,
                CreatedDate = cityMapping.CreatedDate,
                CreatedBy = cityMapping.CreatedBy,
                ModifiedDate = cityMapping.ModifiedDate,
                ModifiedBy = cityMapping.ModifiedBy
            };
        }
    }
}