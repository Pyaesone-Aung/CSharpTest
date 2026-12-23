

using Database_EFCore.AppDbContextModels;
using Domain_Services.Models.UserModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Services.Features.UserFeature;

public class UserServices
{

    private readonly AppDbContext _db;

    // making DI 
    public UserServices(AppDbContext db)
    {
        _db = db;
    }


    public async Task<LoginResponeModel> login(LoginRequestModel request)
    {
        var user =await _db.TblUsers.FirstOrDefaultAsync(u => u.UserName == request.Username && u.Password == request.Password);
        if (user is null)
        {
            return new LoginResponeModel
            {
                IsSuccess = false,
                Message = "Invalid username or password"
            };
        }
        return new LoginResponeModel
        {
            IsSuccess = true,
            Message = "Login successful"
        };
    }
    public async Task<UserListResponseModel> GetUsersAsync(UserListRequestModel request) // also can use like GetUsers,containing async behins it is only a naming system
    {
        try
        {

            var users = await _db.TblUsers
                                 .AsNoTracking()
                                 .ToListAsync();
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
    public async Task<UserEditResponseModel> GetUserAsync(UserEditRequestModel request)
    {

        try
        {

            var user =  await  _db.TblUsers
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.Id == request.Id);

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
    public async Task<UserCreateResponseModel> CreateUserAsync(UserCreateRequestModel request)
    {
        TblUser user = new TblUser
        {
            UserName = request.Username,
            Password = request.Password
        };

        await _db.TblUsers.AddAsync(user);//Entity အသစ်ကို Change Tracker ထဲ ထည့်တယ်။
        await _db.SaveChangesAsync();

        return new UserCreateResponseModel
        {
            Id = user.Id,
            IsSuccess = true,
            Message = "User created successfully"
        };
    }


    
    public async Task<UserPatchResponseModel> PatchUser( int id,UserPatchRequestModel request)
    {
        var user = await _db.TblUsers
                             .AsNoTracking()
                             .FirstOrDefaultAsync(u => u.Id == id);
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

        _db.Entry(user).State = EntityState.Modified; // AsNoTracking() သုံးထားတဲ့ Entity ကို Update လုပ်ချင်ရင် ဒီလို ပြန်လည် Track လုပ်ပေးရမယ်။
        int result = await _db.SaveChangesAsync();

        return new UserPatchResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "User updated successfully" : "No changes were made"
        };


    }


    // 

    public async Task<UserDeleteResponseModel> DeleteUser(UserDeleteRequestModel request)
    {
        var user = await     _db.TblUsers
                                 
                                 .FirstOrDefaultAsync(u => u.Id == request.Id);
        if (user is null)
        {
            return new UserDeleteResponseModel
            {
                IsSuccess = false,
                Message = "User not found"
            };
        }
        _db.TblUsers.Remove(user);

        int result = await _db.SaveChangesAsync();
        return new UserDeleteResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "User deleted successfully" : "Failed to delete user"
        };
    }
      
}
