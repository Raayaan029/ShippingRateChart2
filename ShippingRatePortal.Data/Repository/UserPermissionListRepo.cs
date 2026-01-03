////using ShippingRatePortal.Data.Entities.AccessSettings;
////using ShippingRatePortal.Data.Repository.Interface;
//using ShippingRatePortal.Data.Entities;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ShippingRatePortal.Data.Repository
//{
//    public class UserPermissionListRepo
//        : RepoBaseModelCore._AbsGeneralRepositories<AppDbContext, UserPermissionList, int>,
//        IUserPermissionListRepo
//    {
//        public UserPermissionListRepo(AppDbContext context) : base(context)
//        {
//        }

//        public override IQueryable<UserPermissionList> FilterDeleted()
//        {
//            _Query = base.FilterActive().Where(x => !x.DeletedDate.HasValue);
//            return _Query;
//        }
//    }
//}
