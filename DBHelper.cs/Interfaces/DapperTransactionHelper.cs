using Dapper;
using System;
using System.Data;
using System.Data.SqlClient;

public interface IDapperTransactionHelper : IDisposable
{
   public void Execute(string connectionString, Action<IDbConnection, IDbTransaction> action);
    public T Execute<T>(string connectionString, Func<IDbConnection, IDbTransaction, T> action);
    public void Commit();
    public T ExecuteScalar<T>(string connectionString, string sql, object param = null, IDbTransaction transaction = null);
    
}

public class DapperTransactionHelper : IDapperTransactionHelper
{
    private IDbConnection _connection;
    private IDbTransaction _transaction;

    public void Execute(string connectionString, Action<IDbConnection, IDbTransaction> action)
    {
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        _transaction = _connection.BeginTransaction();

        try
        {
            action(_connection, _transaction);
        }
        catch (Exception)
        {
            Rollback();
            throw;
        }
    }

    public T ExecuteScalar<T>(string connectionString, string sql, object param = null, IDbTransaction transaction = null)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            return connection.ExecuteScalar<T>(sql, param, transaction);
        }
    }

    public T Execute<T>(string connectionString, Func<IDbConnection, IDbTransaction, T> action)
    {
        _connection = new SqlConnection(connectionString);
        _connection.Open();
        _transaction = _connection.BeginTransaction();

        try
        {
            return action(_connection, _transaction);
        }
        catch (Exception)
        {
            Rollback();
            throw;
        }
    }

    public void Commit()
    {
        _transaction?.Commit();
    }

    private void Rollback()
    {
        try
        {
            _transaction?.Rollback();
        }
        catch (Exception)
        {
            
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _connection?.Dispose();
    }

   
}