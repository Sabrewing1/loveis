using System.Collections.Generic;

namespace Znakomstva.Data.Models
{
    public class Interest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }

        public List<UserInterest> UserInterests { get; set; } = new List<UserInterest>();
    }
}
