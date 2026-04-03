

using SocialMediaBackend.Model;
using System.Collections.Generic;

namespace SocialMediaBackend.Services
{
    public class DashboardService
    {

        public List<DashboardModel> GetDashboardData()
        {
            return new List<DashboardModel>
            {
                new DashboardModel { Count = 1987, Growth = 12, IsUp = true },
                new DashboardModel { Count = 1044, Growth = 99, IsUp = true },
                new DashboardModel { Count = 11000, Growth = 1099, IsUp = true }, 
                new DashboardModel { Count = 8239, Growth = 144, IsUp = false },

                new DashboardModel { Count = 87, Growth = 3, IsUp = true },
                new DashboardModel { Count = 52, Growth = 2, IsUp = false },
                new DashboardModel { Count = 5462, Growth = 2257, IsUp = true },
                new DashboardModel { Count = 52, Growth = 1375, IsUp = true },
                new DashboardModel { Count = 117, Growth = 303, IsUp = true },
                new DashboardModel { Count = 507, Growth = 553, IsUp = true },
                new DashboardModel { Count = 107, Growth = 10, IsUp = false },
                new DashboardModel { Count = 1407, Growth = 12, IsUp = false }
            };
        }
    }
}