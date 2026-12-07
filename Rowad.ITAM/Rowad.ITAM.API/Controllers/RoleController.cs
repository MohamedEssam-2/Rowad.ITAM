using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults; 
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize(Roles = "Admin")]
    public class RoleController(UserManager<ApplicationUser> _userManager,RoleManager<IdentityRole> _roleManager) : AppControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleManager.Roles.Select(e => e.Name).ToListAsync();
            return Ok(roles);
        }

        [HttpPost("{roleName:alpha}")]
        public async Task<IActionResult> CreateNewRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return BadRequest("Role Name Is Required Here . ");
            }

            var roleExist = await _roleManager.RoleExistsAsync(roleName);
            if (roleExist)
            {
                return BadRequest("Role Is Already Exist .");
            }

            var result = await _roleManager.CreateAsync(new IdentityRole { Name = roleName });
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();

        }

        [HttpDelete("{roleName:alpha}")]
        public async Task<IActionResult> DeleteRoleAsync(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return BadRequest();
            }
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                return NotFound("Role Not Found");
            }

            var users = await _userManager.GetUsersInRoleAsync(roleName);
            if (users != null)
            {
                foreach (var user in users)
                {
                    var result = await _userManager.RemoveFromRoleAsync(user, roleName);
                    if (!result.Succeeded)
                    {
                        return BadRequest();
                    }
                }
            }
                var restult = await _roleManager.DeleteAsync(role);
                if (!restult.Succeeded)
                {
                    return BadRequest(restult.Errors);
                }
                return Ok(restult);
            
        }
        [HttpPost("AssignRole/{UserId}/{roleName:alpha}")]
        public async Task<IActionResult> AssignRoleAsync(string roleName, string UserId)
            {
                if (string.IsNullOrWhiteSpace(roleName) || string.IsNullOrWhiteSpace(UserId))
                {
                    return BadRequest();
                }

                var user = await _userManager.FindByIdAsync(UserId);
                if (user == null)
                {
                    return NotFound($"Cant Find User With This Id {UserId} .");
                }

                var roleExist = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    return NotFound("Role Is Not Found . ");
                }

            if (await _userManager.IsInRoleAsync(user, roleName))
                return Conflict("User already has this role.");

            var result = await _userManager.AddToRoleAsync(user, roleName);

                if (!result.Succeeded)
                {
                   return BadRequest(result.Errors);
                }

                return Ok(result);


            }

        [HttpDelete("UnAssignRole/{UserId}/{roleName:alpha}")]
        public async Task<IActionResult> UnAssignRoleAsync(string roleName, string UserId)
            {
                if (string.IsNullOrEmpty(roleName) || string.IsNullOrEmpty(UserId))
                {
                    return BadRequest();
                }

                var user = await _userManager.FindByIdAsync(UserId);
                if (user == null)
                {
                    return NotFound($"Cant Find User With This Id {UserId} .");
                }

                var roleExist = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    return NotFound("Role Is Not Found . ");
                }

            if (!await _userManager.IsInRoleAsync(user, roleName))
                return Conflict("User does not have this role.");

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);
                if (!result.Succeeded)
                {
                    return BadRequest("Falied To UnAssign Role From This User");
                }

                return Ok(result);
            }
        }

    }

