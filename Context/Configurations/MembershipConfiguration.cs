using GymManagementSystemNew.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemNew.Context.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(E => E.Id);

            builder.Property(x => x.CreatedAy)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
