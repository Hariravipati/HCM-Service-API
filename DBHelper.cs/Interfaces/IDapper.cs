using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace DBHelper.cs.Interfaces
{
    public interface IDapper
    {
        DbConnection GetDbconnection(string Connectionstring);
        // private string Connectionstring = "DefaultConnection";
        T Get<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure);
        List<T> GetAll<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure);
        int Execute(string Connectionstring, string sp, object parms, CommandType commandType = CommandType.StoredProcedure);
        T Insert<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure);
        T Update<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure);
        Boolean SqlBulkCopy(SqlConnection Connectionstring, string TableName, DataTable dataTable, SqlTransaction transaction);

    }
    public class DPP : IDapper
    {
        private readonly IConfiguration _config;
        //private string Connectionstring = "DefaultConnection";

        public DPP(IConfiguration config)
        {
            _config = config;
        }
        public void Dispose()
        {

        }

        public int Execute(string Connectionstring, string sp, object parms, CommandType commandType = CommandType.StoredProcedure)
        {
            int result;
            using IDbConnection db = new SqlConnection(Connectionstring);

            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();
                using var tran = db.BeginTransaction();
                try
                {
                    result = db.Execute(sp, parms, transaction: tran);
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
                db.Close();
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }
            return result;
        }

        public T Get<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.Text)
        {
            using IDbConnection db = new SqlConnection(Connectionstring);
            return db.Query<T>(sp, parms, commandType: commandType).FirstOrDefault();
        }

        public List<T> GetAll<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using IDbConnection db = new SqlConnection(Connectionstring);
            return db.Query<T>(sp, parms, commandType: commandType).ToList();
        }

        public DbConnection GetDbconnection(string Connectionstring)
        {
            return new SqlConnection(Connectionstring);
        }

        public T Insert<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            T result;
            using IDbConnection db = new SqlConnection(Connectionstring);
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                using var tran = db.BeginTransaction();
                try
                {
                    result = db.Query<T>(sp, parms, commandType: commandType, transaction: tran).FirstOrDefault();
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
                if (db.State == ConnectionState.Open)
                    db.Close();
            }
            return result;
        }

        public T Update<T>(string Connectionstring, string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            T result;
            using IDbConnection db = new SqlConnection(Connectionstring);
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                using var tran = db.BeginTransaction();
                try
                {
                    result = db.Query<T>(sp, parms, commandType: commandType, transaction: tran).FirstOrDefault();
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
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return result;
        }

        public Boolean SqlBulkCopy(SqlConnection Connectionstring, string TableName, DataTable dataTable, SqlTransaction transaction)
        {
            try
            {
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(Connectionstring, SqlBulkCopyOptions.Default, transaction))
                {
                    bulkCopy.BulkCopyTimeout = 120;
                    bulkCopy.BatchSize = 10000;
                    bulkCopy.DestinationTableName = TableName;
                    bulkCopy.WriteToServer(dataTable);

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Excption At BulkInsert for Table : {TableName}  and Execption Is: {ex.InnerException.ToString()}");

            }
        }
    }
}
