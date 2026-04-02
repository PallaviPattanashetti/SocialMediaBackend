using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SocialMediaBackend.Model
{
    public class DashboardModel
    {
        public int Count { get; set; }

        public int Growth { get; set; }
        
        public bool IsUp { get; set; }
    }
}