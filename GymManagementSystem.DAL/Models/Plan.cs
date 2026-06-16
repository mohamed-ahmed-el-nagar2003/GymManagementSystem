using GymManagementSystem.DAL.Models;

namespace GymManagementSystem_New.Models
{

    public class Plan : BaseEntity
    {

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public string DurationDays { get; set; }
        public decimal Price { get; set; }

        public bool IsActive { get; set; }

    }
}
