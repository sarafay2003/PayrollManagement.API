using PayrollManagement.API.Data;
using PayrollManagement.API.Models;

namespace PayrollManagement.API.Services
{
    public class AuditService
    {
        private readonly AppDbContext _context;
        public AuditService(AppDbContext context)
        {
            _context = context;
        }
        public void Log(int userId, string action, string entity, string ip)
        {
            _context.AuditLogs.Add(new AuditLog { UserId = userId, Action = action, Entity = entity, Timestamp = DateTime.UtcNow, IpAddress = ip });
            _context.SaveChanges();
        }
    }
}
