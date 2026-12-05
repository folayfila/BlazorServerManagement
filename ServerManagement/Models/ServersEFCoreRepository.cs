using Microsoft.EntityFrameworkCore;
using ServerManagement.Data;

namespace ServerManagement.Models
{
    public class ServersEFCoreRepository : IServersEFCoreRepository
    {
        private readonly IDbContextFactory<ServerManagementContext> contextFactory;

        public ServersEFCoreRepository(IDbContextFactory<ServerManagementContext> contextFactory)
        {
            this.contextFactory = contextFactory;
        }

        public void AddServer(Server server)
        {
            ServerManagementContext db = this.contextFactory.CreateDbContext();
            db.Servers.Add(server);
            db.SaveChanges();
        }

        public List<Server> GetServers()
        {
            ServerManagementContext db = this.contextFactory.CreateDbContext();
            return db.Servers.ToList();
        }

        public List<Server> GetServerByCity(string city)
        {
            ServerManagementContext db = this.contextFactory.CreateDbContext();
            return db.Servers.Where(x => (x.City != null) && (x.City == city)).ToList();
        }

        public Server? GetServerById(int id)
        {
            ServerManagementContext db = this.contextFactory.CreateDbContext();
            return db.Servers.Find(id);
        }

        public void UpdateServer(int id, Server server)
        {
            if (server != null)
            {
                ServerManagementContext db = this.contextFactory.CreateDbContext();
                Server serverToUpdate = GetServerById(id);
                if (serverToUpdate != null)
                {
                    serverToUpdate = server;
                    db.SaveChanges();
                }
            }
        }

        public void DeleteServer(int id)
        {
            ServerManagementContext db = this.contextFactory.CreateDbContext();
            Server server = db.Servers.Find(id);
            if (server != null)
            {
                db.Servers.Remove(server);
                db.SaveChanges();
            }
        }

        public List<Server> SearchServers(string filter)
        {
            ServerManagementContext db = this.contextFactory.CreateDbContext();
            return db.Servers.Where(x =>
                (x.Name != null) && (x.Name.Contains(filter)))
                .ToList();
        }
    }
}