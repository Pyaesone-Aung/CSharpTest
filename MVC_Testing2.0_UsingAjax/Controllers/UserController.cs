using Domain_Services.Features.UserFeature;
using Domain_Services.Models.UserModels;
using Microsoft.AspNetCore.Mvc;

namespace MVC_Testing2._0_UsingAjax.Controllers
{
    public class UserController : Controller
    {

        private readonly UserServices service;

        public UserController(UserServices service)
        {
            this.service = service;
        }


        public IActionResult Index()
        {
            return View();// if no parameter is passed then it will return the view with the same name as the action method name
        }
        public async Task<IActionResult> GetUsers()
        {
            var model =await service.GetUsersAsync(new UserListRequestModel());
            return Json(model);
        }

        
        [ActionName("Create")]
        public IActionResult CreateUser()
        {
            return View("CreateUsers");
        }
        [HttpPost]
        [ActionName("Save")]
        public async Task<IActionResult> SaveAsync(UserCreateRequestModel request)
        {
            var model =  await service.CreateUserAsync(request);
            return Json(model);
        }


        
        [ActionName("Edit")]
        public async Task<IActionResult> EditUser(int id)
        {
            var model = await service.GetUserAsync(new UserEditRequestModel { Id = id });
            return View(model);// if no parameter is passed then it will return the view with the same name as the ActionNme(attribute) if it this attribute contaion 
        }
        [HttpPost]
        [ActionName("Update")]

        public async Task<IActionResult> UpdateUserAsync(int id,UserPatchRequestModel request)
        {
            var model = await service.PatchUser(id,request);
            return Json(model);
        }


        
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var model = await service.DeleteUser(new UserDeleteRequestModel { Id = id });
            return Json(model);
        }
    }
    }

