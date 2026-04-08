using AccessSystem.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AccessSystem.Models;

namespace AccessSystem.Services
{
    public class LogService
    {
        private readonly AppDbContext _context;

        public LogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddLogAsync(string action, string details, string level, string? username, string? ipAddress)
        {
            var log = new Log
            {
                Timestamp = DateTime.UtcNow.AddHours(3), // UTC+3
                Action = action,
                Details = details,
                Level = level,
                Username = username ?? "System",
                IpAddress = ipAddress ?? "0.0.0.0"
            };
            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Log>> GetLogsAsync(DateTime? from, DateTime? to, string? username, string? action)
        {
            var query = _context.Logs.AsQueryable();
            if (from.HasValue)
                query = query.Where(l => l.Timestamp >= from.Value);
            if (to.HasValue)
                query = query.Where(l => l.Timestamp <= to.Value);
            if (!string.IsNullOrEmpty(username))
                query = query.Where(l => l.Username == username);
            if (!string.IsNullOrEmpty(action))
                query = query.Where(l => l.Action == action);
            return await query.OrderByDescending(l => l.Timestamp).ToListAsync();
        }

        public async Task DeleteOldLogsAsync(int daysToKeep = 90)
        {
            var threshold = DateTime.UtcNow.AddHours(3).AddDays(-daysToKeep);
            var oldLogs = _context.Logs.Where(l => l.Timestamp < threshold);
            _context.Logs.RemoveRange(oldLogs);
            await _context.SaveChangesAsync();
        }
    }
}