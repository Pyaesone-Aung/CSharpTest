using Domain_Services.Features.UserFeature;
using Domain_Services.Models.UserModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MVC_Testing.Controllers
{
    [Authorize("admin")]
    public class UserController : Controller
    {

        private readonly UserServices service;

        public UserController(UserServices service)
        {
            this.service = service;
        }


        [ActionName("Index")]
        public async Task<IActionResult> GetUsers()
        {
            ViewData["Message"]= "Querying Users Successfully";//data passing technique from controller to view using ViewData
            var model =await service.GetUsersAsync(new UserListRequestModel());
            return View("GetUsers", model);// GetUsers is the name of the view file(GetUsers.cshtml)
        }

        
        [ActionName("Create")]
        public IActionResult CreateUser()
        {
            TempData["Message"] = "Creating User Successfully";//data passing technique from controller to view using TempData"
            return View("CreateUsers");

        }
        [HttpPost]
        [ActionName("Save")]
        public async Task<IActionResult> SaveAsync(UserCreateRequestModel request)
        {
            var model =  await service.CreateUserAsync(request);
            return Redirect("/User/Index");
        }


        
        [ActionName("Edit")]
        public async Task<IActionResult> EditUser(int id)
        {
            var model = await service.GetUserAsync(new UserEditRequestModel { Id = id });
            return View("EditUser", model);
        }
        [HttpPost]
        [ActionName("Update")]

        public async Task<IActionResult> UpdateUserAsync(int id,UserPatchRequestModel request)
        {
            var model = await service.PatchUser(id,request);
            return Redirect("/User/Index");
        }


        
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var model = await service.DeleteUser(new UserDeleteRequestModel { Id = id });
            return Redirect("/User/Index");
        }
    }
    }

