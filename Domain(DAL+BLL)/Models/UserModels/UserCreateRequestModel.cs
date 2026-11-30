using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_DAL_BLL_.Models.UserModels;

public class UserCreateRequestModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}

public class UserCreateResponseModel
{
    public int Id { get; set; }
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
}






