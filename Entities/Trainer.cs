using GymManagementSystemNew.Entities.Enums;

namespace GymManagementSystemNew.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Specialty { get; set; } = default!;
        public ICollection<Session> Sessions { get; set; } = default!;

    }
}
