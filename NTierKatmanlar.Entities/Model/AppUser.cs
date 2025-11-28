using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NTierKatmanlar.Entities.Model
{
    public class AppUser : IdentityUser<Guid>
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Lastname { get; set; }
    }
}
