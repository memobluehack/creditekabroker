using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Broker.DataAccess.Dapper
{
    public class DapperContext : IDisposable
    {
        protected readonly IDbConnection _context;
        public DapperContext(IDbConnection context)
        {
            _context = context;
        }

        public void Dispose()
        {
            try
            {
                if (_context != null && _context.State == ConnectionState.Open)
                    _context.Close();
                else
                    _context.Dispose();
            }
            finally
            {
                //_context = null;
            }
            GC.SuppressFinalize(this);
        }

        //public async Task<T> GetAsync<T>(string query, DynamicParameters parms)
        //{
        //    //using IDbConnection db = new MySqlConnection(_config.GetConnectionString(Connectionstring));
        //    return await _context.QuerySingleOrDefaultAsync<T>(query, parms);
        //}

        public async Task<T> GetQueryAsync<T>(string query, DynamicParameters parms)
        {
            using IDbConnection db = new MySqlConnection(_context.ConnectionString);
            return await db.QuerySingleOrDefaultAsync<T>(query, parms);
        }

        public async Task<int> ExecuteAsync(string spName, object parameters = null)
        {
            int result = 0;
            try
            {
                using(var conn = new MySqlConnection(_context.ConnectionString)){
                    conn.Open();
                    result = await conn.ExecuteAsync(spName,
                                            parameters,
                                            commandType: CommandType.StoredProcedure,
                                            commandTimeout: 1800);
                    conn.Close();
                }
            }
            catch (System.Exception ex)
            {
                
                throw;
            }
            return result;
        }

        public async Task<int> ExecuteScalarAsync(string spName, object parameters = null)
        {
            int result = 0;
            try
            {
                using (var conn = new MySqlConnection(_context.ConnectionString))
                {
                    conn.Open();
                    result = await conn.ExecuteScalarAsync<int>(spName,
                                            parameters,
                                            commandType: CommandType.StoredProcedure,
                                            commandTimeout: 1800);
                    conn.Close();
                }
            }
            catch (System.Exception ex)
            {

                throw;
            }
            return result;
        }


        public int Execute(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            throw new NotImplementedException();
        }

        public async Task<T> GetAsync<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using IDbConnection db = new MySqlConnection(_context.ConnectionString);
            return await db.QuerySingleOrDefaultAsync<T>(sp, parms, commandType: commandType);
        }

        public async Task<IEnumerable<T>> GetAllAsync<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using IDbConnection db = new MySqlConnection(_context.ConnectionString);
            return await db.QueryAsync<T>(sp, parms, commandType: commandType);
        }

        //public DbConnection GetDbconnection()
        //{
        //    return new MySqlConnection(_config.GetConnectionString(Connectionstring));
        //}

        public async Task<int> Insert(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            int result;
            //using IDbConnection db = new MySqlConnection(_config.GetConnectionString(Connectionstring));
            try
            {
                if (_context.State == ConnectionState.Closed)
                    _context.Open();

                using var tran = _context.BeginTransaction();
                try
                {
                    result = await _context.ExecuteScalarAsync<int>(sp, parms, commandType: commandType, transaction: tran);
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_context.State == ConnectionState.Open)
                    _context.Close();
            }

            return result;
        }

        public T Update<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            T result;
            //using IDbConnection db = new MySqlConnection(_config.GetConnectionString(Connectionstring));
            try
            {
                if (_context.State == ConnectionState.Closed)
                    _context.Open();

                using var tran = _context.BeginTransaction();
                try
                {
                    result = _context.Query<T>(sp, parms, commandType: commandType, transaction: tran).FirstOrDefault();
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_context.State == ConnectionState.Open)
                    _context.Close();
            }

            return result;
        }

    }
}