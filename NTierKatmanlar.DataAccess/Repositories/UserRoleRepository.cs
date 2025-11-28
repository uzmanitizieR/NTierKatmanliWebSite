using NTierKatmanlar.DataAccess.Context;
using NTierKatmanlar.Entities.Model;
using NTierKatmanlar.Entities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierKatmanlar.DataAccess.Repositories
{
    public class UserRoleRepository : Repository<UserRole>, IUseRoleRepository
    {

        public UserRoleRepository(ApplicationDbContext context) : base(context) { }


    }
}
