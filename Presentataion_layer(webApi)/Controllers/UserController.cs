using Domain_DAL_BLL_.Features.UserFeature;
using Domain_DAL_BLL_.Models.UserModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentataion_layer_webApi_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserServices _service;

        public UserController(UserServices service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var response = _service.GetUsers(new UserListRequestModel());
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }

        // api/User/edit/1 or api/User/1
        [HttpGet("edit/{id}")]
        [HttpGet("{id}")]
        public IActionResult GetUser([FromRoute] int id)
        {
            var response = _service.GetUser(new UserEditRequestModel { Id = id });
            if (response is null)
            {
                return NotFound(response);
            }

            return response.IsSuccess ? Ok(response) : NotFound(response);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] UserCreateRequestModel? request)
        {
            if (request is null)
            {
                return BadRequest("Request body is required.");
            }

            var response = _service.CreateUser(request);
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }



        [HttpPatch("{id}")]
        public IActionResult PatchUser([FromRoute] int id, [FromBody] UserPatchRequestModel? request)
        {
            if (request is null)
            {
                return BadRequest("Request body is required.");
            }

            int ID = id;
            var response = _service.PatchUser(ID, request);
            if (response is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }

        // Delete by route id
        [HttpDelete("{id}")]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            var deleteRequest = new UserDeleteRequestModel { Id = id };
            var response = _service.DeleteUser(deleteRequest);
            if (response is null)
            {
                return NotFound(response);
            }

            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }
    }
}
