using Common.DB.MySQL;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Data;
using System.Data.Common;
using System.Text.Json;

namespace Common.DB.MySql
{
    public class MySqlService
    {
        private readonly CacheService _cacheService;
        protected readonly IConfiguration _configuration;
        protected readonly string _serviceKey;

        public MySqlService(IConfiguration configuration, CacheService cacheService, string serviceKey)
        {
            _configuration = configuration;
            _serviceKey = serviceKey;
            _cacheService = cacheService;
        }


        private string GetConnectionString(ReplicaRole role)
        {
            string connectionName = $"{_serviceKey}_master";
            if (role == ReplicaRole.Slave)
            {
                var section = _configuration.GetSection($"DatabaseSlaves:{_serviceKey}");
                var connNames = section.Get<string[]>();
                if (connNames != null && connNames.Length > 0)
                {
                    var idx = _cacheService.AddOrUpdate(_serviceKey, connNames.Length);
                    connectionName = connNames[idx];
                }
            }

            var connString = _configuration.GetConnectionString(connectionName);
            if (string.IsNullOrEmpty(connString))
                throw new InvalidOperationException($"Connection string '{connectionName}' not found.");

            return connString;
        }

        public async Task<DataSet> ExecuteStoredProcedureAsync(string procedureName, IDictionary<string, object>? parameters = null, int commandTimeoutSeconds = 120, ReplicaRole role = ReplicaRole.Master, CancellationToken cancellationToken = default)
        {
            var connString = GetConnectionString(role);

            await using var conn = new MySqlConnection(connString);
            await conn.OpenAsync(cancellationToken).ConfigureAwait(false);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = procedureName;
            cmd.CommandType = CommandType.StoredProcedure;

            // Set command timeout(in seconds)
            if (commandTimeoutSeconds > 0)
            {
                cmd.CommandTimeout = commandTimeoutSeconds;
            }

            if (parameters != null)
            {
                foreach (var kvp in parameters)
                {
                    var param = cmd.CreateParameter();
                    param.ParameterName = "p_" + kvp.Key;
                    param.Value = ConvertJsonElement(kvp.Value);
                    cmd.Parameters.Add(param);
                }
            }

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

            DataSet ds = new DataSet();
            await LoadDataTablesAsync(reader, ds, cancellationToken).ConfigureAwait(false);

            return ds;
        }

        public async Task<DataSet> ExecuteStoredProcedureWithOutputAsync(string procedureName, IDictionary<string, object>? parameters = null, string outputParam = "p_ErrMsg", int commandTimeoutSeconds = 120, ReplicaRole role = ReplicaRole.Master, CancellationToken cancellationToken = default)
        {
            var connString = GetConnectionString(role);

            await using var conn = new MySqlConnection(connString);
            await conn.OpenAsync(cancellationToken).ConfigureAwait(false);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = procedureName;
            cmd.CommandType = CommandType.StoredProcedure;

            // Set command timeout(in seconds)
            if (commandTimeoutSeconds > 0)
            {
                cmd.CommandTimeout = commandTimeoutSeconds;
            }

            // Add input parameters
            if (parameters != null)
            {
                foreach (var kvp in parameters)
                {
                    var param = cmd.CreateParameter();
                    param.ParameterName = kvp.Key;
                    param.Value = ConvertJsonElement(kvp.Value);
                    param.Direction = ParameterDirection.Input;
                    cmd.Parameters.Add(param);
                }
            }

            var errorParam = new MySqlParameter(outputParam, MySqlDbType.VarChar, 500)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(errorParam);
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            DataSet ds = new DataSet();
            await LoadDataTablesAsync(reader, ds, cancellationToken).ConfigureAwait(false);

            string? pError = errorParam.Value?.ToString() ?? null;
            if (pError != null)
            {
                throw new Exception($"Stored procedure '{procedureName}' returned error: {pError}");
            }
            return ds;

        }

        private object? ConvertJsonElement(object value)
        {
            if (value == null)
                return DBNull.Value;

            if (value is JsonElement json)
            {
                return json.ValueKind switch
                {
                    JsonValueKind.String => json.GetString(),
                    JsonValueKind.Number when json.TryGetInt32(out var i) => i,
                    JsonValueKind.Number when json.TryGetInt64(out var l) => l,
                    JsonValueKind.Number when json.TryGetDecimal(out var d) => d,
                    JsonValueKind.Number => json.GetDouble(),
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    _ => json.ToString()
                };
            }

            return value;
        }

        // Helper: read all result sets from a DbDataReader into DataTables added to the provided DataSet.
        private static async Task LoadDataTablesAsync(DbDataReader reader, DataSet ds, CancellationToken cancellationToken)
        {
            var tableIndex = 0;
            do
            {
                var dataTable = new DataTable(tableIndex == 0 ? "Table" : $"Table{tableIndex}");

                // Create columns from reader
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    dataTable.Columns.Add(
                        reader.GetName(i),
                        reader.GetFieldType(i));
                }

                // Read every row
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    var row = dataTable.NewRow();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[i] = reader.IsDBNull(i)
                            ? DBNull.Value
                            : reader.GetValue(i);
                    }

                    dataTable.Rows.Add(row);
                }

                ds.Tables.Add(dataTable);
                tableIndex++;

            } while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false));
        }


        public async Task<MySqlConnection> GetConnectionAsync(string connectionString)
        {
            var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            return connection;
        }

    }
}
