using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;

namespace ShippingRatePortal.Application.Services
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _vendorRepository;

        public VendorService(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }

        public async Task<ServiceResponse<IEnumerable<VendorDto>>> GetAllVendorsAsync()
        {
            try
            {
                var vendors = await _vendorRepository.GetAllVendorsAsync();

                var vendorDtos = vendors.Select(v => new VendorDto
                {
                    Id = v.id,
                    Name = v.name,
                    Address = v.address,
                    ContactNo = v.contactNo,
                    ShippingRateCount = v.ShippingRates?.Count ?? 0,
                    UserId = v.ApplicationUser?.Id,
                    UserEmail = v.ApplicationUser?.Email
                }).ToList();

                return ServiceResponse<IEnumerable<VendorDto>>.SuccessResponse(vendorDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<VendorDto>>.FailureResponse(
                    "Error retrieving vendors",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<VendorDetailDto>> GetVendorByIdAsync(int id)
        {
            try
            {
                var vendor = await _vendorRepository.GetVendorByIdAsync(id);

                if (vendor == null)
                {
                    return ServiceResponse<VendorDetailDto>.FailureResponse($"Vendor with ID {id} not found.");
                }

                var vendorDto = MapToVendorDetailDto(vendor);

                return ServiceResponse<VendorDetailDto>.SuccessResponse(vendorDto);
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorDetailDto>.FailureResponse(
                    "Error retrieving vendor",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<VendorDetailDto>> GetVendorByUserIdAsync(string userId)
        {
            try
            {
                var vendor = await _vendorRepository.GetVendorByUserIdAsync(userId);

                if (vendor == null)
                {
                    return ServiceResponse<VendorDetailDto>.FailureResponse($"Vendor for user ID {userId} not found.");
                }

                var vendorDto = MapToVendorDetailDto(vendor);

                return ServiceResponse<VendorDetailDto>.SuccessResponse(vendorDto);
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorDetailDto>.FailureResponse(
                    "Error retrieving vendor",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<VendorDto>>> SearchVendorsAsync(string? name, string? contactNo)
        {
            try
            {
                var vendors = await _vendorRepository.SearchVendorsAsync(name, contactNo);

                var vendorDtos = vendors.Select(v => new VendorDto
                {
                    Id = v.id,
                    Name = v.name,
                    Address = v.address,
                    ContactNo = v.contactNo,
                    ShippingRateCount = v.ShippingRates?.Count ?? 0,
                    UserId = v.ApplicationUser?.Id,
                    UserEmail = v.ApplicationUser?.Email
                }).ToList();

                return ServiceResponse<IEnumerable<VendorDto>>.SuccessResponse(vendorDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<VendorDto>>.FailureResponse(
                    "Error searching vendors",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<VendorDto>> CreateVendorAsync(CreateVendorDto createVendorDto)
        {
            try
            {
                // Check if contact number already exists
                var contactExists = await _vendorRepository.ContactNoExistsAsync(createVendorDto.ContactNo);
                if (contactExists)
                {
                    return ServiceResponse<VendorDto>.FailureResponse(
                        $"Vendor with contact number '{createVendorDto.ContactNo}' already exists."
                    );
                }

                var vendor = new Vendor
                {
                    name = createVendorDto.Name,
                    address = createVendorDto.Address,
                    contactNo = createVendorDto.ContactNo
                };

                var createdVendor = await _vendorRepository.CreateVendorAsync(vendor);

                var vendorDto = new VendorDto
                {
                    Id = createdVendor.id,
                    Name = createdVendor.name,
                    Address = createdVendor.address,
                    ContactNo = createdVendor.contactNo,
                    ShippingRateCount = 0
                };

                return ServiceResponse<VendorDto>.SuccessResponse(vendorDto, "Vendor created successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorDto>.FailureResponse(
                    "Error creating vendor",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<VendorDto>> UpdateVendorAsync(int id, UpdateVendorDto updateVendorDto)
        {
            try
            {
                var vendor = await _vendorRepository.GetVendorByIdAsync(id);
                if (vendor == null)
                {
                    return ServiceResponse<VendorDto>.FailureResponse($"Vendor with ID {id} not found.");
                }

                // Check if contact number is being changed and if it conflicts
                if (vendor.contactNo != updateVendorDto.ContactNo)
                {
                    var contactExists = await _vendorRepository.ContactNoExistsAsync(updateVendorDto.ContactNo, id);
                    if (contactExists)
                    {
                        return ServiceResponse<VendorDto>.FailureResponse(
                            $"Contact number '{updateVendorDto.ContactNo}' is already in use."
                        );
                    }
                }

                vendor.name = updateVendorDto.Name;
                vendor.address = updateVendorDto.Address;
                vendor.contactNo = updateVendorDto.ContactNo;

                var updatedVendor = await _vendorRepository.UpdateVendorAsync(vendor);

                var shippingRateCount = await _vendorRepository.GetShippingRateCountAsync(id);

                var vendorDto = new VendorDto
                {
                    Id = updatedVendor.id,
                    Name = updatedVendor.name,
                    Address = updatedVendor.address,
                    ContactNo = updatedVendor.contactNo,
                    ShippingRateCount = shippingRateCount
                };

                return ServiceResponse<VendorDto>.SuccessResponse(vendorDto, "Vendor updated successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<VendorDto>.FailureResponse(
                    "Error updating vendor",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<bool>> DeleteVendorAsync(int id)
        {
            try
            {
                var vendor = await _vendorRepository.GetVendorByIdAsync(id);
                if (vendor == null)
                {
                    return ServiceResponse<bool>.FailureResponse($"Vendor with ID {id} not found.");
                }

                // Check if vendor has shipping rates
                if (vendor.ShippingRates != null && vendor.ShippingRates.Any())
                {
                    return ServiceResponse<bool>.FailureResponse(
                        $"Cannot delete vendor '{vendor.name}' because they have {vendor.ShippingRates.Count} shipping rate(s) registered."
                    );
                }

                var result = await _vendorRepository.DeleteVendorAsync(id);

                if (result)
                {
                    return ServiceResponse<bool>.SuccessResponse(true, $"Vendor '{vendor.name}' deleted successfully.");
                }

                return ServiceResponse<bool>.FailureResponse("Failed to delete vendor.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.FailureResponse(
                    "Error deleting vendor",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<ShippingRateBasicDto>>> GetVendorShippingRatesAsync(int id)
        {
            try
            {
                var vendorExists = await _vendorRepository.VendorExistsAsync(id);
                if (!vendorExists)
                {
                    return ServiceResponse<IEnumerable<ShippingRateBasicDto>>.FailureResponse($"Vendor with ID {id} not found.");
                }

                var shippingRates = await _vendorRepository.GetVendorShippingRatesAsync(id);

                var shippingRateDtos = shippingRates.Select(sr => new ShippingRateBasicDto
                {
                    Id = sr.Id,
                    SourceCityCode = sr.SourceCityCode,
                    DestinationCityCode = sr.DestinationCityCode,
                    MinWeight = sr.MinWeight,
                    MaxWeight = sr.MaxWeight,
                    Rate = sr.Rate,
                    Currency = sr.Currency,
                    IsActive = sr.IsActive
                }).ToList();

                return ServiceResponse<IEnumerable<ShippingRateBasicDto>>.SuccessResponse(shippingRateDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<ShippingRateBasicDto>>.FailureResponse(
                    "Error retrieving vendor shipping rates",
                    new List<string> { ex.Message }
                );
            }
        }

        private VendorDetailDto MapToVendorDetailDto(Vendor vendor)
        {
            return new VendorDetailDto
            {
                Id = vendor.id,
                Name = vendor.name,
                Address = vendor.address,
                ContactNo = vendor.contactNo,
                UserId = vendor.ApplicationUser?.Id,
                UserEmail = vendor.ApplicationUser?.Email,
                ShippingRates = vendor.ShippingRates?.Select(sr => new ShippingRateBasicDto
                {
                    Id = sr.Id,
                    SourceCityCode = sr.SourceCityCode,
                    DestinationCityCode = sr.DestinationCityCode,
                    MinWeight = sr.MinWeight,
                    MaxWeight = sr.MaxWeight,
                    Rate = sr.Rate,
                    Currency = sr.Currency,
                    IsActive = sr.IsActive
                }).ToList() ?? new List<ShippingRateBasicDto>()
            };
        }
    }
}