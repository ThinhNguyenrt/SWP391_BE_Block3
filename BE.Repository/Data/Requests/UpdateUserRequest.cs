using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Repository.Data.Requests
{
    public class UpdateUserRequest
    {
        public string Email { get; set; }
        public string Username { get; set; }
        public int RoleId { get; set; }
    }
}
