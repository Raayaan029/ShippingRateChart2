using ShippingRatePortal.Application.Dto;
using ShippingRatePortal.Application.Services.Interface;
using ShippingRatePortal.Data.Entities;
using ShippingRatePortal.Data.Repository.Interface;
using OfficeOpenXml;
using System.Globalization;

namespace ShippingRatePortal.Application.Services
{
    public class ExcelImportService : IExcelImportService
    {
        private readonly IRawExcelImportRepository _importRepository;
        private readonly IRawCityMappingRepository _rawcityMappingRepository;
        private readonly IRawShippingRateRepository _rawshippingRateRepository;
        private readonly ICityMappingRepository _cityMappingRepository;
        private readonly IShippingRateRepository _shippingRateRepository;
        private readonly IVendorRepository _vendorRepository;
        private readonly IWebHostEnvironment _environment;

        public ExcelImportService(
            IRawExcelImportRepository importRepository,
            IRawCityMappingRepository rawcityMappingRepository,
            IRawShippingRateRepository rawshippingRateRepository,
            ICityMappingRepository cityMappingRepository,
            IShippingRateRepository shippingRateRepository,
            IVendorRepository vendorRepository,
            IWebHostEnvironment environment)
        {
            _importRepository = importRepository;
            _rawcityMappingRepository = rawcityMappingRepository;
            _rawshippingRateRepository = rawshippingRateRepository;
            _cityMappingRepository = cityMappingRepository;
            _shippingRateRepository = shippingRateRepository;
            _vendorRepository = vendorRepository;
            _environment = environment;
        }

        public async Task<ServiceResponse<RawExcelImportDto>> ImportExcelFileAsync(ExcelImportRequestDto requestDto)
        {
            try
            {
                if (requestDto.File == null || requestDto.File.Length == 0)
                {
                    return ServiceResponse<RawExcelImportDto>.FailureResponse("No file uploaded.");
                }

                // Validate file type
                var allowedExtensions = new[] { ".xlsx", ".xls" };
                var fileExtension = Path.GetExtension(requestDto.File.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return ServiceResponse<RawExcelImportDto>.FailureResponse("Only Excel files (.xlsx, .xls) are allowed.");
                }

                // Create upload directory if it doesn't exist
                var uploadsPath = Path.Combine(_environment.WebRootPath, "ExcelFiles");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}_{requestDto.File.FileName}";
                var filePath = Path.Combine(uploadsPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await requestDto.File.CopyToAsync(stream);
                }

                // Create import record
                var import = new RawExcelImport
                {
                    FileName = requestDto.File.FileName,
                    FilePath = filePath,
                    FileSize = FormatFileSize(requestDto.File.Length),
                    IsCityMappingFile = requestDto.IsCityMappingFile,
                    IsShippingRateFile = requestDto.IsShippingRateFile,
                    ImportStatus = "Pending"
                };

                var createdImport = await _importRepository.CreateImportAsync(import);

                // Process Excel data based on file type
                if (requestDto.IsCityMappingFile)
                {
                    await ProcessCityMappingExcel(filePath, createdImport.Id);
                }
                else if (requestDto.IsShippingRateFile)
                {
                    await ProcessShippingRateExcel(filePath, createdImport.Id);
                }

                var importDto = MapToRawExcelImportDto(createdImport);
                return ServiceResponse<RawExcelImportDto>.SuccessResponse(importDto, "File imported successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<RawExcelImportDto>.FailureResponse(
                    "Error importing Excel file",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<DuplicateCheckResultDto>> CheckCityMappingDuplicatesAsync(int importId)
        {
            try
            {
                var import = await _importRepository.GetImportByIdAsync(importId);
                if (import == null)
                {
                    return ServiceResponse<DuplicateCheckResultDto>.FailureResponse("Import record not found.");
                }

                var hasDuplicates = await _rawcityMappingRepository.HasDuplicatesAsync(importId);
                var duplicates = await _rawcityMappingRepository.GetDuplicatesAsync(importId);
                var allRecords = await _rawcityMappingRepository.GetByImportIdAsync(importId);

                var result = new DuplicateCheckResultDto
                {
                    RawExcelImportId = importId,
                    FileName = import.FileName,
                    TotalRecords = allRecords.Count(),
                    DuplicateCount = duplicates.Count(),
                    ValidCount = allRecords.Count() - duplicates.Count(),
                    Duplicates = duplicates.Select(d => new DuplicateItemDto
                    {
                        RawRecordId = d.Id,
                        Identifier = d.CityCode,
                        ErrorMessage = $"Duplicate city code: {d.CityCode}"
                    }).ToList()
                };

                return ServiceResponse<DuplicateCheckResultDto>.SuccessResponse(result);
            }
            catch (Exception ex)
            {
                return ServiceResponse<DuplicateCheckResultDto>.FailureResponse(
                    "Error checking duplicates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<DuplicateCheckResultDto>> CheckShippingRateDuplicatesAsync(int importId)
        {
            try
            {
                var import = await _importRepository.GetImportByIdAsync(importId);
                if (import == null)
                {
                    return ServiceResponse<DuplicateCheckResultDto>.FailureResponse("Import record not found.");
                }

                var hasDuplicates = await _rawshippingRateRepository.HasDuplicatesAsync(importId);
                var duplicates = await _rawshippingRateRepository.GetDuplicatesAsync(importId);
                var allRecords = await _rawshippingRateRepository.GetByImportIdAsync(importId);

                var result = new DuplicateCheckResultDto
                {
                    RawExcelImportId = importId,
                    FileName = import.FileName,
                    TotalRecords = allRecords.Count(),
                    DuplicateCount = duplicates.Count(),
                    ValidCount = allRecords.Count() - duplicates.Count(),
                    Duplicates = duplicates.Select(d => new DuplicateItemDto
                    {
                        RawRecordId = d.Id,
                        Identifier = $"{d.VendorId}-{d.SourceCityCode}-{d.DestinationCityCode}-{d.MinWeight}-{d.MaxWeight}",
                        ErrorMessage = $"Duplicate rate for vendor {d.VendorId}, route {d.SourceCityCode}-{d.DestinationCityCode}, weight {d.MinWeight}-{d.MaxWeight}"
                    }).ToList()
                };

                return ServiceResponse<DuplicateCheckResultDto>.SuccessResponse(result);
            }
            catch (Exception ex)
            {
                return ServiceResponse<DuplicateCheckResultDto>.FailureResponse(
                    "Error checking duplicates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<ProcessResultDto>> ProcessCityMappingDataAsync(ProcessRawDataRequestDto requestDto)
        {
            try
            {
                var import = await _importRepository.GetImportByIdAsync(requestDto.RawExcelImportId);
                if (import == null)
                {
                    return ServiceResponse<ProcessResultDto>.FailureResponse("Import record not found.");
                }

                var unprocessedRecords = await _rawcityMappingRepository.GetUnprocessedByImportIdAsync(requestDto.RawExcelImportId);
                var processedCount = 0;
                var failedCount = 0;
                var errors = new List<string>();

                foreach (var rawRecord in unprocessedRecords)
                {
                    try
                    {
                        // Check if city code already exists
                        var existing = await _cityMappingRepository.GetCityMappingByCodeAsync(rawRecord.CityCode);
                        if (existing != null && !requestDto.OverrideExisting)
                        {
                            rawRecord.HasError = true;
                            rawRecord.ErrorMessage = $"City code {rawRecord.CityCode} already exists";
                            await _rawcityMappingRepository.UpdateAsync(rawRecord);
                            failedCount++;
                            continue;
                        }

                        var cityMapping = new CityMapping
                        {
                            CityCode = rawRecord.CityCode,
                            CityName = rawRecord.CityName,
                            Country = rawRecord.Country,
                            Province = rawRecord.Province,
                            Suburb = rawRecord.Suburb,
                            IsActive = rawRecord.IsActive
                        };

                        if (existing != null && requestDto.OverrideExisting)
                        {
                            // Update existing
                            existing.CityName = rawRecord.CityName;
                            existing.Country = rawRecord.Country;
                            existing.Province = rawRecord.Province;
                            existing.Suburb = rawRecord.Suburb;
                            existing.IsActive = rawRecord.IsActive;
                            await _cityMappingRepository.UpdateCityMappingAsync(existing);
                        }
                        else
                        {
                            // Create new
                            await _cityMappingRepository.CreateCityMappingAsync(cityMapping);
                        }

                        rawRecord.IsProcessed = true;
                        await _rawcityMappingRepository.UpdateAsync(rawRecord);
                        processedCount++;
                    }
                    catch (Exception ex)
                    {
                        rawRecord.HasError = true;
                        rawRecord.ErrorMessage = ex.Message;
                        await _rawcityMappingRepository.UpdateAsync(rawRecord);
                        failedCount++;
                        errors.Add($"Record {rawRecord.Id}: {ex.Message}");
                    }
                }

                // Update import status
                import.ImportedRecords = processedCount;
                import.FailedRecords = failedCount;
                import.ImportStatus = "Completed";
                await _importRepository.UpdateImportAsync(import);

                var result = new ProcessResultDto
                {
                    RawExcelImportId = import.Id,
                    FileName = import.FileName,
                    TotalRecords = unprocessedRecords.Count(),
                    ProcessedRecords = processedCount,
                    FailedRecords = failedCount,
                    Errors = errors,
                    Success = failedCount == 0
                };

                return ServiceResponse<ProcessResultDto>.SuccessResponse(result, "Data processing completed.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<ProcessResultDto>.FailureResponse(
                    "Error processing city mapping data",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<ProcessResultDto>> ProcessShippingRateDataAsync(ProcessRawDataRequestDto requestDto)
        {
            try
            {
                var import = await _importRepository.GetImportByIdAsync(requestDto.RawExcelImportId);
                if (import == null)
                {
                    return ServiceResponse<ProcessResultDto>.FailureResponse("Import record not found.");
                }

                var unprocessedRecords = await _rawshippingRateRepository.GetUnprocessedByImportIdAsync(requestDto.RawExcelImportId);
                var processedCount = 0;
                var failedCount = 0;
                var errors = new List<string>();

                foreach (var rawRecord in unprocessedRecords)
                {
                    try
                    {
                        // Check if vendor exists
                        var vendorExists = await _vendorRepository.VendorExistsAsync(rawRecord.VendorId);
                        if (!vendorExists)
                        {
                            rawRecord.HasError = true;
                            rawRecord.ErrorMessage = $"Vendor with ID {rawRecord.VendorId} not found";
                            await _rawshippingRateRepository.UpdateAsync(rawRecord);
                            failedCount++;
                            continue;
                        }

                        // Check for rate conflicts
                        var conflictExists = await _shippingRateRepository.ShippingRateConflictExistsAsync(
                            rawRecord.VendorId,
                            rawRecord.SourceCityCode,
                            rawRecord.DestinationCityCode,
                            rawRecord.MinWeight,
                            rawRecord.MaxWeight);

                        if (conflictExists && !requestDto.OverrideExisting)
                        {
                            rawRecord.HasError = true;
                            rawRecord.ErrorMessage = "Shipping rate conflict exists";
                            await _rawshippingRateRepository.UpdateAsync(rawRecord);
                            failedCount++;
                            continue;
                        }

                        var shippingRate = new ShippingRate
                        {
                            VendorId = rawRecord.VendorId,
                            SourceCityCode = rawRecord.SourceCityCode,
                            DestinationCityCode = rawRecord.DestinationCityCode,
                            MinWeight = rawRecord.MinWeight,
                            MaxWeight = rawRecord.MaxWeight,
                            Rate = rawRecord.Rate,
                            Currency = rawRecord.Currency,
                            IsActive = rawRecord.IsActive
                        };

                        await _shippingRateRepository.CreateShippingRateAsync(shippingRate);

                        rawRecord.IsProcessed = true;
                        await _rawshippingRateRepository.UpdateAsync(rawRecord);
                        processedCount++;
                    }
                    catch (Exception ex)
                    {
                        rawRecord.HasError = true;
                        rawRecord.ErrorMessage = ex.Message;
                        await _rawshippingRateRepository.UpdateAsync(rawRecord);
                        failedCount++;
                        errors.Add($"Record {rawRecord.Id}: {ex.Message}");
                    }
                }

                // Update import status
                import.ImportedRecords = processedCount;
                import.FailedRecords = failedCount;
                import.ImportStatus = "Completed";
                await _importRepository.UpdateImportAsync(import);

                var result = new ProcessResultDto
                {
                    RawExcelImportId = import.Id,
                    FileName = import.FileName,
                    TotalRecords = unprocessedRecords.Count(),
                    ProcessedRecords = processedCount,
                    FailedRecords = failedCount,
                    Errors = errors,
                    Success = failedCount == 0
                };

                return ServiceResponse<ProcessResultDto>.SuccessResponse(result, "Data processing completed.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<ProcessResultDto>.FailureResponse(
                    "Error processing shipping rate data",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<byte[]>> ExportCityMappingsToExcelAsync()
        {
            try
            {
                var cityMappings = await _cityMappingRepository.GetAllCityMappingsAsync();

                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("CityMappings");

                // Headers
                worksheet.Cells[1, 1].Value = "City Code";
                worksheet.Cells[1, 2].Value = "City Name";
                worksheet.Cells[1, 3].Value = "Country";
                worksheet.Cells[1, 4].Value = "Province";
                worksheet.Cells[1, 5].Value = "Suburb";
                worksheet.Cells[1, 6].Value = "Is Active";

                // Data
                var row = 2;
                foreach (var mapping in cityMappings)
                {
                    worksheet.Cells[row, 1].Value = mapping.CityCode;
                    worksheet.Cells[row, 2].Value = mapping.CityName;
                    worksheet.Cells[row, 3].Value = mapping.Country;
                    worksheet.Cells[row, 4].Value = mapping.Province;
                    worksheet.Cells[row, 5].Value = mapping.Suburb;
                    worksheet.Cells[row, 6].Value = mapping.IsActive ? "Yes" : "No";
                    row++;
                }

                // Auto fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                return ServiceResponse<byte[]>.SuccessResponse(package.GetAsByteArray(), "City mappings exported successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<byte[]>.FailureResponse(
                    "Error exporting city mappings",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<byte[]>> ExportShippingRatesToExcelAsync()
        {
            try
            {
                var shippingRates = await _shippingRateRepository.GetAllShippingRatesAsync();

                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("ShippingRates");

                // Headers
                worksheet.Cells[1, 1].Value = "Vendor ID";
                worksheet.Cells[1, 2].Value = "Source City Code";
                worksheet.Cells[1, 3].Value = "Destination City Code";
                worksheet.Cells[1, 4].Value = "Min Weight";
                worksheet.Cells[1, 5].Value = "Max Weight";
                worksheet.Cells[1, 6].Value = "Rate";
                worksheet.Cells[1, 7].Value = "Currency";
                worksheet.Cells[1, 8].Value = "Is Active";

                // Data
                var row = 2;
                foreach (var rate in shippingRates)
                {
                    worksheet.Cells[row, 1].Value = rate.VendorId;
                    worksheet.Cells[row, 2].Value = rate.SourceCityCode;
                    worksheet.Cells[row, 3].Value = rate.DestinationCityCode;
                    worksheet.Cells[row, 4].Value = rate.MinWeight;
                    worksheet.Cells[row, 5].Value = rate.MaxWeight;
                    worksheet.Cells[row, 6].Value = rate.Rate;
                    worksheet.Cells[row, 7].Value = rate.Currency;
                    worksheet.Cells[row, 8].Value = rate.IsActive ? "Yes" : "No";
                    row++;
                }

                // Auto fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                return ServiceResponse<byte[]>.SuccessResponse(package.GetAsByteArray(), "Shipping rates exported successfully.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<byte[]>.FailureResponse(
                    "Error exporting shipping rates",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<IEnumerable<RawExcelImportDto>>> GetAllImportsAsync()
        {
            try
            {
                var imports = await _importRepository.GetAllImportsAsync();
                var importDtos = imports.Select(MapToRawExcelImportDto).ToList();
                return ServiceResponse<IEnumerable<RawExcelImportDto>>.SuccessResponse(importDtos);
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<RawExcelImportDto>>.FailureResponse(
                    "Error retrieving imports",
                    new List<string> { ex.Message }
                );
            }
        }

        public async Task<ServiceResponse<RawExcelImportDto>> GetImportByIdAsync(int id)
        {
            try
            {
                var import = await _importRepository.GetImportByIdAsync(id);
                if (import == null)
                {
                    return ServiceResponse<RawExcelImportDto>.FailureResponse("Import record not found.");
                }

                var importDto = MapToRawExcelImportDto(import);
                return ServiceResponse<RawExcelImportDto>.SuccessResponse(importDto);
            }
            catch (Exception ex)
            {
                return ServiceResponse<RawExcelImportDto>.FailureResponse(
                    "Error retrieving import",
                    new List<string> { ex.Message }
                );
            }
        }

        #region Private Methods

        private async Task ProcessCityMappingExcel(string filePath, int importId)
        {
            using var package = new ExcelPackage(new FileInfo(filePath));
            var worksheet = package.Workbook.Worksheets[0];
            var rowCount = worksheet.Dimension.Rows;

            var rawMappings = new List<RawCityMapping>();

            for (int row = 2; row <= rowCount; row++) // Start from row 2 (skip header)
            {
                var rawMapping = new RawCityMapping
                {
                    RawExcelImportId = importId,
                    CityCode = worksheet.Cells[row, 1].GetValue<string>() ?? string.Empty,
                    CityName = worksheet.Cells[row, 2].GetValue<string>() ?? string.Empty,
                    Country = worksheet.Cells[row, 3].GetValue<string>() ?? "Nepal",
                    Province = worksheet.Cells[row, 4].GetValue<string>(),
                    Suburb = worksheet.Cells[row, 5].GetValue<string>(),
                    IsActive = true
                };

                rawMappings.Add(rawMapping);
            }

            await _rawcityMappingRepository.CreateBulkAsync(rawMappings);

            // Update import record with total records
            var import = await _importRepository.GetImportByIdAsync(importId);
            if (import != null)
            {
                import.TotalRecords = rawMappings.Count;
                await _importRepository.UpdateImportAsync(import);
            }
        }

        private async Task ProcessShippingRateExcel(string filePath, int importId)
        {
            using var package = new ExcelPackage(new FileInfo(filePath));
            var worksheet = package.Workbook.Worksheets[0];
            var rowCount = worksheet.Dimension.Rows;

            var rawRates = new List<RawShippingRate>();

            for (int row = 2; row <= rowCount; row++) // Start from row 2 (skip header)
            {
                var rawRate = new RawShippingRate
                {
                    RawExcelImportId = importId,
                    VendorId = worksheet.Cells[row, 1].GetValue<int>(),
                    SourceCityCode = worksheet.Cells[row, 2].GetValue<string>() ?? string.Empty,
                    DestinationCityCode = worksheet.Cells[row, 3].GetValue<string>() ?? string.Empty,
                    MinWeight = worksheet.Cells[row, 4].GetValue<decimal>(),
                    MaxWeight = worksheet.Cells[row, 5].GetValue<decimal>(),
                    Rate = worksheet.Cells[row, 6].GetValue<decimal>(),
                    Currency = worksheet.Cells[row, 7].GetValue<string>() ?? "NPR",
                    IsActive = true
                };

                rawRates.Add(rawRate);
            }

            await _rawshippingRateRepository.CreateBulkAsync(rawRates);

            // Update import record with total records
            var import = await _importRepository.GetImportByIdAsync(importId);
            if (import != null)
            {
                import.TotalRecords = rawRates.Count;
                await _importRepository.UpdateImportAsync(import);
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double len = bytes;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private RawExcelImportDto MapToRawExcelImportDto(RawExcelImport import)
        {
            return new RawExcelImportDto
            {
                Id = import.Id,
                FileName = import.FileName,
                FilePath = import.FilePath,
                FileSize = import.FileSize,
                TotalRecords = import.TotalRecords,
                ImportedRecords = import.ImportedRecords,
                FailedRecords = import.FailedRecords,
                IsCityMappingFile = import.IsCityMappingFile,
                IsShippingRateFile = import.IsShippingRateFile,
                ImportStatus = import.ImportStatus,
                ErrorMessage = import.ErrorMessage,
                CreatedDate = import.CreatedDate
            };
        }

        #endregion
    }
}