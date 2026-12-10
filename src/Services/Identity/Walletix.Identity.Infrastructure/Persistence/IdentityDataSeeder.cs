namespace Walletix.Identity.Infrastructure.Persistence;

public class IdentityDataSeeder(IConfiguration configuration, IdentityDbContext dbContext, ISecurityService securityService, IOutboxWriter outboxWriter) : IDataSeeder
{
    public async Task SeedAllAsync()
    {
        var adminRoleId = configuration.GetValue<Guid>("AuthSettings:Roles:Admin:Id");
        var userRoleId = configuration.GetValue<Guid>("AuthSettings:Roles:User:Id");

        if (!await dbContext.Roles.AnyAsync())
        {
            var adminRoleName = configuration.GetValue<string>("AuthSettings:Roles:Admin:Name")!;
            var userRoleName = configuration.GetValue<string>("AuthSettings:Roles:User:Name")!;

            var roles = new List<Role>
            {
                new() { Id = adminRoleId, Name = adminRoleName },
                new() { Id = userRoleId, Name = userRoleName }
            };

            await dbContext.Roles.AddRangeAsync(roles);

            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Users.AnyAsync())
        {
            var userId = configuration.GetValue<Guid>("AuthSettings:AdminUser:Id");
            var fullName = configuration.GetValue<string>("AuthSettings:AdminUser:FullName")!;
            var mobile = configuration.GetValue<string>("AuthSettings:AdminUser:Mobile")!;
            var passwordHash = securityService.HashPassword(configuration.GetValue<string>("AuthSettings:AdminUser:Password")!);

            var adminUser = new User
            {
                Id = userId,
                FullName = fullName,
                Mobile = mobile,
                PasswordHash = passwordHash,
                UserRoles = new List<UserRole>
                {
                    new() { RoleId = adminRoleId },
                    new() { RoleId = userRoleId }
                }
            };

            await dbContext.AddAsync(adminUser);

            var userRegisteredIntegrationEvent = new UserRegisteredIntegrationEvent(Guid.NewGuid(), adminUser.Id, adminUser.FullName, adminUser.Mobile);

            await outboxWriter.WriteAsync(userRegisteredIntegrationEvent, CancellationToken.None);

            await dbContext.SaveChangesAsync();
        }
    }
}
