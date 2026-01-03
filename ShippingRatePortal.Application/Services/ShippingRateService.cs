using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Application.Services
{
    public class ShippingRateService : IShippingRateService
    {
        private readonly IShippingRateRepository _shippingRateRepository;
        private readonly IVendorRepository _vendorRepository;

        public ShippingRateService(IShippingRateRepository shippingRateRepository, IVendorRepository vendorRepository)
        {
            _shippingRateRepository = shippingRateRepository;
            _vendorRepository = vendorRepository;
        }

        public async Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetAllShippingRatesAsync()
        {
            try
            {
                var shippingRates = await _shippingRateRepository.GetAllShippingRatesAsync();
                var shippingRateDtos = shippingRates.Select(MapToShippingRateDto).ToList();
                return ServiceResponse<IEnumerable<ShippingRateDto>>.SuccessResponse(shippingRateDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<ShippingRateDto>>.FailureResponse(
                    "Error retrieving shipping rates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<ShippingRateDetailDto>> GetShippingRateByIdAsync(int id)
        {
            try
            {
                var shippingRate = await _shippingRateRepository.GetShippingRateByIdAsync(id);
                if (shippingRate == null)
                {
                    return ServiceResponse<ShippingRateDetailDto>.FailureResponse($"Shipping rate with ID {id} not found.");
                }

                var shippingRateDto = MapToShippingRateDetailDto(shippingRate);
                return ServiceResponse<ShippingRateDetailDto>.SuccessResponse(shippingRateDto);
            }
            catch (Exception ex)
            {
                return ServiceResponse<ShippingRateDetailDto>.FailureResponse(
                    "Error retrieving shipping rate",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetShippingRatesByVendorAsync(int vendorId)
        {
            try
            {
                var vendorExists = await _vendorRepository.VendorExistsAsync(vendorId);
                if (!vendorExists)
                {
                    return ServiceResponse<IEnumerable<ShippingRateDto>>.FailureResponse($"Vendor with ID {vendorId} not found.");
                }

                var shippingRates = await _shippingRateRepository.GetShippingRatesByVendorAsync(vendorId);
                var shippingRateDtos = shippingRates.Select(MapToShippingRateDto).ToList();
                return ServiceResponse<IEnumerable<ShippingRateDto>>.SuccessResponse(shippingRateDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<ShippingRateDto>>.FailureResponse(
                    "Error retrieving vendor shipping rates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetShippingRatesByCityCodesAsync(string sourceCityCode, string destinationCityCode)
        {
            try
            {
                var shippingRates = await _shippingRateRepository.GetShippingRatesByCityCodesAsync(sourceCityCode, destinationCityCode);
                var shippingRateDtos = shippingRates.Select(MapToShippingRateDto).ToList();
                return ServiceResponse<IEnumerable<ShippingRateDto>>.SuccessResponse(shippingRateDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<ShippingRateDto>>.FailureResponse(
                    "Error retrieving shipping rates for city codes",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<ShippingRateDto>>> SearchShippingRatesAsync(int? vendorId, string? sourceCityCode, string? destinationCityCode, decimal? weight)
        {
            try
            {
                var shippingRates = await _shippingRateRepository.SearchShippingRatesAsync(vendorId, sourceCityCode, destinationCityCode, weight);
                var shippingRateDtos = shippingRates.Select(MapToShippingRateDto).ToList();
                return ServiceResponse<IEnumerable<ShippingRateDto>>.SuccessResponse(shippingRateDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<ShippingRateDto>>.FailureResponse(
                    "Error searching shipping rates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<ShippingRateDto>>> GetActiveShippingRatesAsync()
        {
            try
            {
                var shippingRates = await _shippingRateRepository.GetActiveShippingRatesAsync();
                var shippingRateDtos = shippingRates.Select(MapToShippingRateDto).ToList();
                return ServiceResponse<IEnumerable<ShippingRateDto>>.SuccessResponse(shippingRateDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<ShippingRateDto>>.FailureResponse(
                    "Error retrieving active shipping rates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<ShippingRateQuoteDto>>> GetApplicableShippingRatesAsync(ShippingRateQueryDto queryDto)
        {
            try
            {
                var shippingRates = await _shippingRateRepository.GetApplicableShippingRatesAsync(
                    queryDto.SourceCityCode,
                    queryDto.DestinationCityCode,
                    queryDto.Weight);

                var quoteDtos = shippingRates.Select(sr => new ShippingRateQuoteDto
                {
                    ShippingRateId = sr.Id,
                    VendorId = sr.VendorId,
                    VendorName = sr.Vendor.name,
                    Rate = sr.Rate,
                    Currency = sr.Currency,
                    EstimatedDelivery = CalculateEstimatedDelivery(sr), // You can implement this based on your business logic
                    MinWeight = sr.MinWeight,
                    MaxWeight = sr.MaxWeight
                }).ToList();

                return ServiceResponse<IEnumerable<ShippingRateQuoteDto>>.SuccessResponse(quoteDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<ShippingRateQuoteDto>>.FailureResponse(
                    "Error retrieving applicable shipping rates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<ShippingRateDto>> CreateShippingRateAsync(CreateShippingRateDto createShippingRateDto)
        {
            try
            {
                // Check if vendor exists
                var vendorExists = await _vendorRepository.VendorExistsAsync(createShippingRateDto.VendorId);
                if (!vendorExists)
                {
                    return ServiceResponse<ShippingRateDto>.FailureResponse($"Vendor with ID {createShippingRateDto.VendorId} not found.");
                }

                // Check for rate conflicts (overlapping weight ranges for same vendor and route)
                var conflictExists = await _shippingRateRepository.ShippingRateConflictExistsAsync(
                    createShippingRateDto.VendorId,
                    createShippingRateDto.SourceCityCode,
                    createShippingRateDto.DestinationCityCode,
                    createShippingRateDto.MinWeight,
                    createShippingRateDto.MaxWeight);

                if (conflictExists)
                {
                    return ServiceResponse<ShippingRateDto>.FailureResponse(
                        "A shipping rate already exists for this vendor and route with overlapping weight range."
                    );
                }

                var shippingRate = new ShippingRate
                {
                    VendorId = createShippingRateDto.VendorId,
                    SourceCityCode = createShippingRateDto.SourceCityCode,
                    DestinationCityCode = createShippingRateDto.DestinationCityCode,
                    MinWeight = createShippingRateDto.MinWeight,
                    MaxWeight = createShippingRateDto.MaxWeight,
                    Rate = createShippingRateDto.Rate,
                    Currency = createShippingRateDto.Currency,
                    IsActive = createShippingRateDto.IsActive
                };

                var createdShippingRate = await _shippingRateRepository.CreateShippingRateAsync(shippingRate);
                var shippingRateDto = MapToShippingRateDto(createdShippingRate);

                return ServiceResponse<ShippingRateDto>.SuccessResponse(shippingRateDto, "Shipping rate created successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<ShippingRateDto>.FailureResponse(
                    "Error creating shipping rate",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<ShippingRateDto>> UpdateShippingRateAsync(int id, UpdateShippingRateDto updateShippingRateDto)
        {
            try
            {
                var shippingRate = await _shippingRateRepository.GetShippingRateByIdAsync(id);
                if (shippingRate == null)
                {
                    return ServiceResponse<ShippingRateDto>.FailureResponse($"Shipping rate with ID {id} not found.");
                }

                // Check for rate conflicts (excluding current rate)
                var conflictExists = await _shippingRateRepository.ShippingRateConflictExistsAsync(
                    updateShippingRateDto.VendorId,
                    updateShippingRateDto.SourceCityCode,
                    updateShippingRateDto.DestinationCityCode,
                    updateShippingRateDto.MinWeight,
                    updateShippingRateDto.MaxWeight,
                    id);

                if (conflictExists)
                {
                    return ServiceResponse<ShippingRateDto>.FailureResponse(
                        "A shipping rate already exists for this vendor and route with overlapping weight range."
                    );
                }

                shippingRate.VendorId = updateShippingRateDto.VendorId;
                shippingRate.SourceCityCode = updateShippingRateDto.SourceCityCode;
                shippingRate.DestinationCityCode = updateShippingRateDto.DestinationCityCode;
                shippingRate.MinWeight = updateShippingRateDto.MinWeight;
                shippingRate.MaxWeight = updateShippingRateDto.MaxWeight;
                shippingRate.Rate = updateShippingRateDto.Rate;
                shippingRate.Currency = updateShippingRateDto.Currency;
                shippingRate.IsActive = updateShippingRateDto.IsActive;

                var updatedShippingRate = await _shippingRateRepository.UpdateShippingRateAsync(shippingRate);
                var shippingRateDto = MapToShippingRateDto(updatedShippingRate);

                return ServiceResponse<ShippingRateDto>.SuccessResponse(shippingRateDto, "Shipping rate updated successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<ShippingRateDto>.FailureResponse(
                    "Error updating shipping rate",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<bool>> DeleteShippingRateAsync(int id)
        {
            try
            {
                var shippingRate = await _shippingRateRepository.GetShippingRateByIdAsync(id);
                if (shippingRate == null)
                {
                    return ServiceResponse<bool>.FailureResponse($"Shipping rate with ID {id} not found.");
                }

                var result = await _shippingRateRepository.DeleteShippingRateAsync(id);

                if (result)
                {
                    return ServiceResponse<bool>.SuccessResponse(true, "Shipping rate deleted successfully.");
                }

                return ServiceResponse<bool>.FailureResponse("Failed to delete shipping rate.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.FailureResponse(
                    "Error deleting shipping rate",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<bool>> RestoreShippingRateAsync(int id)
        {
            try
            {
                var result = await _shippingRateRepository.RestoreShippingRateAsync(id);

                if (result)
                {
                    return ServiceResponse<bool>.SuccessResponse(true, "Shipping rate restored successfully.");
                }

                return ServiceResponse<bool>.FailureResponse("Failed to restore shipping rate. It may not exist or is not deleted.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.FailureResponse(
                    "Error restoring shipping rate",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<bool>> ToggleShippingRateStatusAsync(int id, bool isActive)
        {
            try
            {
                var result = await _shippingRateRepository.ToggleShippingRateStatusAsync(id, isActive);

                if (result)
                {
                    var status = isActive ? "activated" : "deactivated";
                    return ServiceResponse<bool>.SuccessResponse(true, $"Shipping rate {status} successfully.");
                }

                return ServiceResponse<bool>.FailureResponse("Failed to toggle shipping rate status. It may not exist or is deleted.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.FailureResponse(
                    "Error toggling shipping rate status",
                    new List<string> { ex.Message }
                );
            }
        }

        private ShippingRateDto MapToShippingRateDto(ShippingRate shippingRate)
        {
            return new ShippingRateDto
            {
                Id = shippingRate.Id,
                VendorId = shippingRate.VendorId,
                VendorName = shippingRate.Vendor?.name ?? "Unknown Vendor",
                SourceCityCode = shippingRate.SourceCityCode,
                DestinationCityCode = shippingRate.DestinationCityCode,
                MinWeight = shippingRate.MinWeight,
                MaxWeight = shippingRate.MaxWeight,
                Rate = shippingRate.Rate,
                Currency = shippingRate.Currency,
                IsActive = shippingRate.IsActive
            };
        }

        private ShippingRateDetailDto MapToShippingRateDetailDto(ShippingRate shippingRate)
        {
            return new ShippingRateDetailDto
            {
                Id = shippingRate.Id,
                VendorId = shippingRate.VendorId,
                VendorName = shippingRate.Vendor?.name ?? "Unknown Vendor",
                SourceCityCode = shippingRate.SourceCityCode,
                DestinationCityCode = shippingRate.DestinationCityCode,
                MinWeight = shippingRate.MinWeight,
                MaxWeight = shippingRate.MaxWeight,
                Rate = shippingRate.Rate,
                Currency = shippingRate.Currency,
                IsActive = shippingRate.IsActive,
                CreatedDate = shippingRate.CreatedDate,
                CreatedBy = shippingRate.CreatedBy,
                ModifiedDate = shippingRate.ModifiedDate,
                ModifiedBy = shippingRate.ModifiedBy
            };
        }

        private string CalculateEstimatedDelivery(ShippingRate shippingRate)
        {
            // Implement your business logic for delivery estimation
            // This is a simple example - adjust based on your requirements
            return "3-5 business days";
        }
    }
}