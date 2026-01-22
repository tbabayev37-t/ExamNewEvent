using ExamNewEvent.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamNewEvent.Configurations
{
    public class SpeakerConfiguration : IEntityTypeConfiguration<Speaker>
    {
        public void Configure(EntityTypeBuilder<Speaker> builder)
        {
            builder.Property(x => x.Fullname).IsRequired().HasMaxLength(128);
            builder.Property(x => x.ImagePath).IsRequired().HasMaxLength(1024);
            builder.HasOne(x => x.Position).WithMany(x => x.Speakers).HasForeignKey(x => x.PositionId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
