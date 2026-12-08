using Cafe.Domain.Entities;
using Cafe.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Cafe.Persistence.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var entitiyType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entitiyType.ClrType))
                {
                    //wrapper yapýyoruz, yani sorgulara otomatik olarak silinmiþ olanlarý getirme filtresi ekliyoruz
                    //select * from table where IsDeleted = false olanlar gelsin sadece diyeceðiz
                    modelBuilder.Entity(entitiyType.ClrType)
                                .HasQueryFilter(ConvertToDeleteFilter(entitiyType.ClrType));
                }
            }


            base.OnModelCreating(modelBuilder);
        }


        private static LambdaExpression ConvertToDeleteFilter(Type type)
        {
            var parameter = Expression.Parameter(type, "e");
            var property = Expression.Property(Expression.Convert(parameter, typeof(BaseEntity)), "IsDeleted");
            var notDeleted = Expression.Not(property);
            return Expression.Lambda(notDeleted, parameter);
            //ýsdeleted false olanalr gelcek soft delete için
        }


        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<History> Histories { get; set; }
        public DbSet<Example> Examples { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Contact> Contacts { get; set; }






    }
}
