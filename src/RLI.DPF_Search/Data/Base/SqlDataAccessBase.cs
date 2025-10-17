using System.Data;
using System.Data.SqlClient;
using Serilog;

namespace RLI.Enterprise.DPF_Lookup.Data.Base
{
    public abstract class SqlDataAccessBase
    {
        protected readonly IConfiguration ____RULE_VIOLATION____Configuration____RULE_VIOLATION____;

        protected SqlDataAccessBase(IConfiguration configuration)
        {
            ____RULE_VIOLATION____Configuration____RULE_VIOLATION____ = configuration;
        }

        protected async Task<T> ExecuteStoredProcedureAsync<T>(
            string connectionStringKey,
            string storedProcedure,
            Func<SqlDataReader, T> resultMapper,
            params SqlParameter[] parameters)
        {
            var connectionString = ConnectionUtil.GetConnectionString(connectionStringKey, ____RULE_VIOLATION____Configuration____RULE_VIOLATION____);
            using var connection = new SqlConnection(connectionString);
            try
            {
                await connection.OpenAsync();
                using var cmd = new SqlCommand(storedProcedure, connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using var reader = await cmd.ExecuteReaderAsync();
                return resultMapper(reader);
            }
            catch (SqlException sqlEx)
            {
                Log.Error("SQL error in {Procedure}: {Error}, Number: {Number}",
                    storedProcedure, sqlEx.Message, sqlEx.Number);
                throw new DpfDataAccessException(
                    $"Database error occurred while executing {storedProcedure}: {sqlEx.Message}", sqlEx);
            }
            catch (Exception ex) when (ex is not DpfDataAccessException)
            {
                Log.Error("Unexpected error in {Procedure}: {Error}", storedProcedure, ex.Message);
                throw new DpfDataAccessException(
                    $"An unexpected error occurred while executing {storedProcedure}", ex);
            }
        }
    }
}
