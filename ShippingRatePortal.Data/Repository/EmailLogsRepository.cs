using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShippingRatePortal.Data.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ShippingRatePortal.Data.Repository
{
    public interface IEmailLogsRepository
    {
        Task<IEnumerable<EmailLog>> GetListAsync(bool trackEntity);
        Task<EmailLog> Add(EmailLog service);
        Task<EmailLog> Update(EmailLog service);
        Task<EmailLog> GetById(int id);
    }

    public class EmailLogsRepository : IEmailLogsRepository
    {
        private readonly AppDbContext _appDbContext;
        public EmailLogsRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<EmailLog> Add(EmailLog data)
        {
            _appDbContext.EmailLogs.Add(data);
            await _appDbContext.SaveChangesAsync();
            return data;
        }

        public async Task<EmailLog> GetById(int id)
        {
            var faq = await _appDbContext.EmailLogs.FindAsync(id);

            if (faq == null)
            {
                throw new Exception($"Faq with ID {id} not found");
            }

            return faq;
        }

        public async Task<IEnumerable<EmailLog>> GetListAsync(bool trackEntity)
        {
            var data = _appDbContext.EmailLogs;
            IQueryable<EmailLog> dataList = data;

            if (!trackEntity)
                dataList = data;

            return await Task.FromResult(dataList);
        }

        public async Task<EmailLog> Update(EmailLog data)
        {
            try
            {
                _appDbContext.EmailLogs.Update(data);
                await _appDbContext.SaveChangesAsync();
                return data;
            }
            catch (Exception ex)
            {
                // Handle the exception or log it as needed
                throw new Exception($"Failed to update Email. {ex.Message}", ex);
            }
        }
    }
}
