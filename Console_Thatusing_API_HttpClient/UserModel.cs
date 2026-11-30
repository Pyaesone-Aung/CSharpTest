using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console_Thatusing_API_Testing
{
    public class UserModel
    {
        public int Id { get; set; }

        public string UserName { get; set; } = null!;

        public string Password { get; set; } = null!;
    }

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

    public class UserPatchRequestModel
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public class UserPatchResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class UserDeleteRequestModel
    {
        public int Id { get; set; }

    }

    public class UserDeleteResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

    }
}
