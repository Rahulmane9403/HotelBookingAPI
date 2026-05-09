using Microsoft.Data.SqlClient;

namespace HotelBookingAPI.Connection
{
    public class SqlConnectionFactory
    {
        //IConfiguration is used to access values from appsettings.json, like connection strings.
        private readonly IConfiguration _configuration;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection CreateConnection() => new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
    }
}
