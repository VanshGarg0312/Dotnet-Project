using Enterprise.Data;
using Enterprise.Models;
using Microsoft.AspNetCore.Mvc;

namespace Enterprise.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly EnterpriseDataContext _context;
        public RoleController(EnterpriseDataContext context)
        {
            _context = context;
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            var roles = _context.Roles.ToList();
            return Ok(roles);
        }


        [HttpPost]
        public ActionResult Create([FromBody] Role role)
        {
            if (role == null)
            {
                return BadRequest();
            }

            Role roleToUpdate = new Role{RoleName = role.RoleName};
            _context.Roles.Add(roleToUpdate);
            _context.SaveChanges();
        
            
            return Ok("Yes Update");
        }
        
    }
}