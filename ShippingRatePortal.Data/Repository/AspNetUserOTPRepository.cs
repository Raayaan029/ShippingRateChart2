using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ShippingRatePortal.Data.Entities;

namespace ShippingRatePortal.Data.Repository
{
    public interface IAspNetUserOTPRepository
    {
        IQueryable<AspNetUserOTP> GetList(bool TrackEntity);
        Task<AspNetUserOTP> Add(AspNetUserOTP service);
        Task Delete(int id);
        Task<AspNetUserOTP> Update(AspNetUserOTP service);
        IQueryable<AspNetUserOTP> GetById(int id);
        IQueryable<AspNetUserOTP> GetByUserEmail(string username);
    }

    public class AspNetUserOTPRepository : IAspNetUserOTPRepository
    {
        private readonly AppDbContext _appDbContext;
        public AspNetUserOTPRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public IQueryable<AspNetUserOTP> GetList(bool TrackEntity)
        {
            var data = _appDbContext.AspNetUserOTPs; 
            IQueryable<AspNetUserOTP> dataList = data;
            if (!TrackEntity)
                dataList = data.AsNoTracking();
            return dataList;
        }

        public async Task<AspNetUserOTP> Add(AspNetUserOTP data)
        {
            await _appDbContext.AspNetUserOTPs.AddAsync(data);
            await _appDbContext.SaveChangesAsync();
            return data;
        }

        public async Task Delete(int id)
        {
            var data = await GetById(id).FirstAsync();
            _appDbContext.Remove(data);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<AspNetUserOTP> Update(AspNetUserOTP data)
        {
            _appDbContext.AspNetUserOTPs.Update(data);
            await _appDbContext.SaveChangesAsync();
            return data;
        }

        public IQueryable<AspNetUserOTP> GetById(int id)
        {
            return _appDbContext.AspNetUserOTPs.AsNoTracking()
                .Where(x => x.Id == id);
        }
        public IQueryable<AspNetUserOTP> GetByUserEmail(string email)
        {
            return _appDbContext.AspNetUserOTPs.AsNoTracking().Where(x => x.Email == email);
        }
    }
}
