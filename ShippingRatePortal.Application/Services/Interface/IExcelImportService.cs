using ShippingRatePortal.Application.Dto;

namespace ShippingRatePortal.Application.Services.Interface
{
    public interface IExcelImportService
    {
        Task<ServiceResponse<RawExcelImportDto>> ImportExcelFileAsync(ExcelImportRequestDto requestDto);
        Task<ServiceResponse<DuplicateCheckResultDto>> CheckCityMappingDuplicatesAsync(int importId);
        Task<ServiceResponse<DuplicateCheckResultDto>> CheckShippingRateDuplicatesAsync(int importId);
        Task<ServiceResponse<ProcessResultDto>> ProcessCityMappingDataAsync(ProcessRawDataRequestDto requestDto);
        Task<ServiceResponse<ProcessResultDto>> ProcessShippingRateDataAsync(ProcessRawDataRequestDto requestDto);
        Task<ServiceResponse<IEnumerable<RawExcelImportDto>>> GetAllImportsAsync();
        Task<ServiceResponse<RawExcelImportDto>> GetImportByIdAsync(int id);
        Task<ServiceResponse<byte[]>> ExportCityMappingsToExcelAsync();
        Task<ServiceResponse<byte[]>> ExportShippingRatesToExcelAsync();
    }
}