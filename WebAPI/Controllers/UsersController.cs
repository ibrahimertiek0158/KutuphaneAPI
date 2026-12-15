using Business.Abstract;
using Core.Entities.Concrete;
using Entities.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("add")]
        public IActionResult Add(UserAddDto userAddDto)
        {
            var result = _userService.AddUser(userAddDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("update")]
        public IActionResult Update(User user)
        {
            var result = _userService.Update(user);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("delete")]
        public IActionResult Delete(UserDeleteDto userDeleteDto)
        {
            var result = _userService.Delete(userDeleteDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = _userService.GetAll();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbyid")]
        public IActionResult GetById(int id)
        {
            var result = _userService.GetById(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getuser")]
        public IActionResult GetUser(UserSearchDto userSearchDto)
        {
            var result = _userService.GetUserForUpdate(userSearchDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getclaimsbyuserid")]
        public IActionResult GetClaimsByUserId(int userId)
        {
            var result = _userService.GetClaimsByUserId(userId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getallclaims")]
        public IActionResult GetAllClaims()
        {
            var result = _userService.GetAllClaims();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }


        [HttpPost("addclaim")]
        public IActionResult AddClaim(UserOperationClaim userOperationClaim)
        {
            var result = _userService.AddUserClaim(userOperationClaim);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("deleteclaim")]
        public IActionResult DeleteClaim(UserOperationClaim userOperationClaim)
        {
            var result = _userService.DeleteUserClaim(userOperationClaim);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("updateuserclaims")]
        public IActionResult UpdateUserClaims(UserRoles userRolesDto)
        {
            var result = _userService.UpdateUserClaims(userRolesDto.UserId, userRolesDto.OperationClaimIds);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("updateuser")]
        public IActionResult UpdateUser(UserForUpdateDto userForUpdateDto)
        {
            var result = _userService.UpdateUser(userForUpdateDto);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }


        [HttpGet("getbyemail")]
        public IActionResult GetByEmail(string email)
        {
            var result = _userService.GetByEmail(email); //**Bu Method Önemli Eklenecek**
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpGet("getbyname")]
        public IActionResult GetByName(string name)
        {
            var result = _userService.GetByName(name); //**Bu Method Önemli Eklenecek**
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
