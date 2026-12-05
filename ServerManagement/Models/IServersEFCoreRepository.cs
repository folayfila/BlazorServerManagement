namespace ServerManagement.Models
{
    public interface IServersEFCoreRepository
    {
        void AddServer(Server server);
        void DeleteServer(int id);
        List<Server> GetServerByCity(string city);
        Server? GetServerById(int id);
        List<Server> GetServers();
        List<Server> SearchServers(string filter);
        void UpdateServer(int id, Server server);
    }
}