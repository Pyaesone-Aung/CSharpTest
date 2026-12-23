using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Services.Models.UserModels
{
    public class LoginRequestModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponeModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}
