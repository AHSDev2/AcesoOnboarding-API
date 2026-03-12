using Acesohealth.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Dynamic;
using static Acesohealth.Core.Common.Enums.CommonEnums;
using Microsoft.EntityFrameworkCore;

namespace Acesohealth.Infrastructure.Implementation
{
    public class BaseRepository : IBaseRepository
    {
        //protected DataContext _dataContext;
        private readonly IConfiguration _Configuration;

        // Sql connection strings for database
        private string _connectionString = string.Empty;


        public BaseRepository(IConfiguration configuration)
        {
            _Configuration = configuration;
            _connectionString = _Configuration["ConnectionStrings:AppConnectionString"];
        }

        /// <summary>
        /// Returns the first result set based on the type of the requested entity.
        /// Example : To get details of an address based on address id.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        public T GetFirstOrDefault<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            T result = default;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = conn.QueryFirstOrDefault<T>(sql, parameters, null, commandTimeout, commandType);
            }

            return result;
        }

        /// <summary>
        /// Returns the first result set based on the type of the requested entity.
        /// Example : To get details of an address based on address id.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        public async Task<T> GetFirstOrDefaultAsync<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            T result = default;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = await conn.QueryFirstOrDefaultAsync<T>(sql, parameters, null, commandTimeout, commandType);
            }

            return result;
        }

        /// <summary>
        /// Returns an collection of the type of requested entity.
        /// Example: To list of all address.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        public IEnumerable<T> Get<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            IEnumerable<T> result = default;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = conn.Query<T>(sql, parameters, null, true, commandTimeout, commandType);
            }

            return result;
        }

        /// <summary>
        /// Returns an collection of the type of requested entity.
        /// Example: To list of all address.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param> 
        /// <returns></returns>
        public async Task<IEnumerable<T>> GetAsync<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            IEnumerable<T> result = default;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = await conn.QueryAsync<T>(sql, parameters, null, commandTimeout, commandType);
            }

            return result;
        }

        /// <summary>
        /// Adds an entity. 
        /// The onus of getting the Id of the newly added entity is on each class that implements this API.
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param> 
        /// <returns></returns>
        public int Add(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            var result = 0;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = conn.Execute(sql, parameters, null, commandTimeout, commandType);
            }

            return result;
        }

        /// <summary>
        /// Adds an entity. 
        /// The onus of getting the Id of the newly added entity is on each class that implements this API.
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param> 
        /// <returns></returns>
        public async Task<int> AddAsync(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null, dynamic logmodel = null, EntityState entityState = 0)
        {
            var result = 0;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = await conn.ExecuteAsync(sql, parameters, null, commandTimeout, commandType);
            }

            //if (logmodel != null)
            //{
            //    //Insert record in audit log table
            //    await SaveAuditLogAsync(logmodel, entityState);
            //}

            return result;
        }

        /// <summary>
        /// This method return boolean  value
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param> 
        /// <returns></returns>
        public async Task<T> ExecuteScalarAsync<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null, dynamic logmodel = null, EntityState entityState = 0)
        {
            dynamic result;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = await conn.ExecuteScalarAsync<T>(sql, parameters, null, commandTimeout, commandType);
            }

            //TODO:need to check later
            //if (logmodel != null)
            //{
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        entityState = (result == "modified") ? EntityState.Modified : EntityState.Added;
            //    }
            //    //Insert record in audit log table
            //    await SaveAuditLogAsync(logmodel, entityState);
            //}

            return result;
        }

        /// <summary>
        /// This method return boolean  value
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param> 
        /// <returns></returns>
        public T ExecuteScalar<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            dynamic result;

            using (IDbConnection conn = GetConnection(databaseName))
            {
                result = conn.ExecuteScalar<T>(sql, parameters, null, commandTimeout, commandType);
            }

            return result;
        }

        /// <summary>
        /// Updates an entity. 
        /// The onus of getting the Id of the newly added entity is on each class that implements this API.
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>  
        /// <returns></returns>
        public async Task<int> UpdateAsync(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            return await AddAsync(databaseName, sql, parameters, commandTimeout, commandType);
        }

        /// <summary>
        /// Deletes an entity. 
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>   
        public async Task DeleteAsync(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            using (IDbConnection conn = GetConnection(databaseName))
            {
                await conn.ExecuteAsync(sql, parameters, null, commandTimeout, commandType);
            }
        }

        /// <summary>
        /// Returns multiple results based on the types specified.
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        public async Task<SqlMapper.GridReader> GetMultipleQueryAsync(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            SqlMapper.GridReader result;
            IDbConnection conn = GetConnection(databaseName);

            result = await conn.QueryMultipleAsync(sql, parameters, null, commandTimeout, commandType);

            return result;
        }

        /// <summary>
        /// Returns multiple results based on the types specified.
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        public SqlMapper.GridReader GetMultipleQuery(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            SqlMapper.GridReader result;
            IDbConnection conn = GetConnection(databaseName);

            result = conn.QueryMultiple(sql, parameters, null, commandTimeout, commandType);

            return result;
        }


        /// <summary>
        /// Returns multiple results based on the types specified.
        /// </summary>
        /// <typeparam name="T1"></typeparam>
        /// <typeparam name="T2"></typeparam>
        /// <typeparam name="T3"></typeparam>
        /// <typeparam name="T4"></typeparam>
        /// <typeparam name="T5"></typeparam>
        /// <typeparam name="T6"></typeparam>
        /// <typeparam name="T7"></typeparam>
        /// <typeparam name="T8"></typeparam>
        /// <typeparam name="T9"></typeparam>
        /// <typeparam name="T10"></typeparam>
        /// <typeparam name="T11"></typeparam>
        /// <typeparam name="T12"></typeparam>
        /// <typeparam name="T13"></typeparam>
        /// <typeparam name="T14"></typeparam>
        /// <typeparam name="T15"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        public async Task<dynamic> GetMultipleAsync<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null)
        {
            dynamic result = new ExpandoObject();

            using (IDbConnection conn = GetConnection(databaseName))
            {
                using (var multi = await conn.QueryMultipleAsync(sql, parameters, null, commandTimeout, commandType))
                {
                    var t1 = multi.Read<T1>();
                    var t2 = multi.Read<T2>();
                    var t3 = multi.Read<T3>();
                    var t4 = multi.Read<T4>();
                    var t5 = multi.Read<T5>();
                    var t6 = multi.Read<T6>();
                    var t7 = multi.Read<T7>();
                    var t8 = multi.Read<T8>();
                    var t9 = multi.Read<T9>();
                    var t10 = multi.Read<T10>();
                    var t11 = multi.Read<T11>();
                    var t12 = multi.Read<T12>();
                    var t13 = multi.Read<T13>();
                    var t14 = multi.Read<T14>();
                    var t15 = multi.Read<T15>();

                    result.Item1 = t1;
                    result.Item2 = t2;
                    result.Item3 = t3;
                    result.Item4 = t4;
                    result.Item5 = t5;
                    result.Item6 = t6;
                    result.Item7 = t7;
                    result.Item8 = t8;
                    result.Item9 = t9;
                    result.Item10 = t10;
                    result.Item11 = t11;
                    result.Item12 = t12;
                    result.Item13 = t13;
                    result.Item14 = t14;
                    result.Item15 = t15;
                }
            }

            return result;
        }


        /// <summary>
        /// Returns the sql connection based on the database against which the comnection is requested for.
        /// </summary>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        private IDbConnection GetConnection(DatabaseName databaseName)
        {
            string connectionString = string.Empty;

            if (databaseName == DatabaseName.AcesoHealthcare)
            {
                connectionString = _connectionString;
            }
            return new SqlConnection(connectionString);
        }

    }
}
