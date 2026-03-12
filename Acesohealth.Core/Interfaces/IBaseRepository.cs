using System.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using static Acesohealth.Core.Common.Enums.CommonEnums;

namespace Acesohealth.Core.Interfaces
{
    public interface IBaseRepository
    {
        /// <summary>
        /// Returns one (first) element of the result set
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        T GetFirstOrDefault<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);

        /// <summary>
        /// Returns one (first) element of the result set
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        Task<T> GetFirstOrDefaultAsync<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);

        /// <summary>
        /// Returns list of elements
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        IEnumerable<T> Get<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);

        /// <summary>
        /// Returns list of elements
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        Task<IEnumerable<T>> GetAsync<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);

        /// <summary>
        /// Inserts an entity and returns the id of the newly inserted entity
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        int Add(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);
        /// <summary>
        /// Inserts an entity and returns the id of the newly inserted entity
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        Task<int> AddAsync(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null, dynamic logmodel = null, EntityState entityState = 0);

        /// <summary>
        /// This method return boolean  value
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param> 
        /// <returns></returns>
        Task<T> ExecuteScalarAsync<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null, dynamic logmodel = null, EntityState entityState = 0);

        /// <summary>
        /// This method return boolean  value
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param> 
        /// <returns></returns>
        T ExecuteScalar<T>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);

        /// <summary>
        /// Returns multiple results based on the types specified.
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        Task<SqlMapper.GridReader> GetMultipleQueryAsync(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);

        /// <summary>
        /// Returns multiple results based on the types specified.
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <param name="databaseName"></param>
        /// <returns></returns>
        SqlMapper.GridReader GetMultipleQuery(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);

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
        Task<dynamic> GetMultipleAsync<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);
        Task DeleteAsync(DatabaseName databaseName, string sql, object parameters = null, int? commandTimeout = null, CommandType? commandType = null);
    }
}
