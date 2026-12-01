
using Database_layer_EFcoreDbFirst_.AppDbContextModels;
using Domain_DAL_BLL_.Models.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_DAL_BLL_.Features.UserFeature;

public class UserServices
{

    private readonly AppDbContext _db;

    // making DI 
    public UserServices(AppDbContext db)
    {
        _db = db;
    }

    public UserListResponseModel GetUsers(UserListRequestModel request)
    {
        try
        {

            var users = _db.TblUsers.ToList();
            List<UserModel> userList = new List<UserModel>();

            foreach (var user in users)
            {
                UserModel model = new UserModel
                {
                    Id = user.Id,
                    Username = user.UserName,
                    Password = user.Password
                };

                userList.Add(model);
            }

            return new UserListResponseModel
            {
                Users = userList,
                IsSuccess = true,
                Message = "Users fetched successfully"
            };
        }
        catch (Exception ex)
        {

            return new UserListResponseModel
            {
                IsSuccess = false,
          
                Message = $"Error fetching users: {ex.ToString()}"
            };
        }

    }

    // api/User/edit/1 or api/User/1
    public UserEditResponseModel GetUser(UserEditRequestModel request)
    {

        try
        {

            var user = _db.TblUsers.FirstOrDefault(u => u.Id == request.Id);

            if (user is null)
            {
                return new UserEditResponseModel
                {
                    IsSuccess = false,
                    Message = "User not found"
                };
            }

            return new UserEditResponseModel
            {
                Id = user.Id,
                Username = user.UserName,
                Password = user.Password,
                IsSuccess = true,
                Message = "User found"
            };

        }
        catch (Exception ex)
        {
            return new UserEditResponseModel
            {
                IsSuccess = false,
                Message = $"Error fetching user: {ex.ToString()}"
            };  

        }
    }
    public UserCreateResponseModel CreateUser(UserCreateRequestModel request)
    {
        TblUser user = new TblUser
        {
            UserName = request.Username,
            Password = request.Password
        };

        _db.TblUsers.Add(user);
        _db.SaveChanges();

        return new UserCreateResponseModel
        {
            Id = user.Id,
            IsSuccess = true,
            Message = "User created successfully"
        };
    }


    
    public UserPatchResponseModel PatchUser( int id,UserPatchRequestModel request)
    {
        var user = _db.TblUsers.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return new UserPatchResponseModel
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }

        if (!string.IsNullOrEmpty(request.Username))
        {
            user.UserName = request.Username;
        }

        if (!string.IsNullOrEmpty(request.Password))
        {
            user.Password = request.Password;
        }

        int result = _db.SaveChanges();

        return new UserPatchResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "User updated successfully" : "No changes were made"
        };


    }


    // 

    public UserDeleteResponseModel DeleteUser(UserDeleteRequestModel request)
    {
        var user = _db.TblUsers.FirstOrDefault(u => u.Id == request.Id);
        if (user is null)
        {
            return new UserDeleteResponseModel
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }
        _db.TblUsers.Remove(user);
        int result = _db.SaveChanges();
        return new UserDeleteResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "User deleted successfully" : "Failed to delete user"
        };
    }
      
}
