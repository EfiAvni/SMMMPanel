using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SmmmPanel.Web.Data;

namespace SmmmPanel.Web.Services
{
    public class BackupService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public BackupService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public byte[] BackupDatabase()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            var builder = new SqliteConnectionStringBuilder(connectionString);
            var dbPath = builder.DataSource;

            // We will use the Online Backup API of SQLite
            // Since EF Core manages the connection, we can get the connection string or reuse the connection.
            // Best approach for hot backup is using SqliteConnection.BackupDatabase method.

            var tempBackupPath = Path.Combine(Path.GetTempPath(), $"SmmmBackup_{DateTime.Now:yyyyMMddHHmmss}.db");

            using (var source = new SqliteConnection(connectionString))
            using (var destination = new SqliteConnection($"Data Source={tempBackupPath}"))
            {
                source.Open();
                destination.Open();

                // Backup source database to destination database
                source.BackupDatabase(destination);
            }

            var bytes = File.ReadAllBytes(tempBackupPath);
            File.Delete(tempBackupPath);
            
            return bytes;
        }
    }
}
