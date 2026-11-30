using Asp_dotnte_Web_Api_Test.Model;
using Database_EFcore_DBFirst.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Asp_dotnte_Web_Api_Test.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{

    private readonly AppDbContext _db;

    public UserController()
    {
        _db = new AppDbContext();
    }

    [HttpGet]
    public IActionResult GetUsers()
    {
      var users = _db.TblUsers.ToList();
        return Ok(users);
    }

    // api/User/edit/1 or api/User/1
     [HttpGet("edit/{id}")]
     [HttpGet("{id}")]
     public IActionResult GetUser([FromRoute]UserEditRequestModel request)
     {

        var user = _db.TblUsers.FirstOrDefault(u => u.Id == request.Id);
        if (user is null)
        {
            return NotFound("User not found");
        }

        return Ok(user);

     }

     [HttpPost]
    public IActionResult CreateUser([FromBody] UserCreateRequestModel request)
    {
        TblUser user = new TblUser
        {
            UserName = request.Username,
            Password = request.Password
        };

        _db.TblUsers.Add(user);
        _db.SaveChanges();

        return Ok(new UserCreateResponseModel
        {
            Id = user.Id,
            IsSuccess = true,
            Message = "User created successfully"
        });
    }


  [HttpPatch("{Id}")]
  public IActionResult PatchUser([FromRoute] int id, [FromBody]UserPatchRequestModel request)
   {
        var user = _db.TblUsers.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return NotFound(
                new UserPatchResponseModel
                {
                    IsSuccess = false,
                    Message = "User not found"
                });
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

        return Ok(new UserPatchResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "User updated successfully" : "No changes were made"
        });


    }


   // 
   [HttpDelete("{id}")]
   public IActionResult DeleteUser([FromRoute] UserDeleteRequestModel request)
   {
     var user = _db.TblUsers.FirstOrDefault(u => u.Id == request.Id);
        if (user is null)
        {
            return NotFound(
                new UserDeleteResponseModel
                {
                    IsSuccess = false,
                    Message = "User not found"
                });
        }
        _db.TblUsers.Remove(user);
        int result = _db.SaveChanges();
        return Ok(new UserDeleteResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "User deleted successfully" : "Failed to delete user"
        });

    }


 }

