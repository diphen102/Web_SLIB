using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        public SqlConnection GetConnection() => new SqlConnection(_connectionString);
    }

}
