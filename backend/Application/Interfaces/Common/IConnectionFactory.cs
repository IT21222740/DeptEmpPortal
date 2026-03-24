using System.Data;

namespace Application.Interfaces.Common
{
    public interface IConnectionFactory
    {
        IDbConnection GetConnection();
    }
}
