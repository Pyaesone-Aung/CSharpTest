using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Services.Models.UserModels;

public class UserDeleteRequestModel
{

    public int Id { get; set; }
}

public class UserDeleteResponseModel
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }

}
