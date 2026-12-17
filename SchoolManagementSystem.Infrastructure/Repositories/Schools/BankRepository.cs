using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.Banks.Repositories;

namespace SchoolManagementSystem.Infrastructure.Repositories.Schools;

public class BankRepository : GenericRepository<Bank>, IBankRepository
{
    private readonly ApplicationDbContext _context;
    public BankRepository(ApplicationDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService)
    {
        _context = context;
    }
}
