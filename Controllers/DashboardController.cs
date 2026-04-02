

using Microsoft.AspNetCore.Mvc;
using SocialMediaBackend.Services;
using SocialMediaBackend.Model;

namespace SocialMediaBackend.Controllers
{
    [ApiController]
  
    [Route("api/[controller]")] 
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;

  
        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("data")]
        public ActionResult<DashboardModel> GetDashboard()
        {
            var result = _dashboardService.GetDashboardData();
            
            if (result == null)
            {
                return NotFound("Dashboard data could not be found.");
            }

            return Ok(result);
        }
    }
}