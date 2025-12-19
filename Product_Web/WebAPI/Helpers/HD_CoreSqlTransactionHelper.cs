using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WebAPI.Helpers
{
    public class SqlTransactionHelper
    {
        SqlConnection sqlConnection;
        SqlTransaction sqlTransaction;
        private bool disposed = false;

        public SqlTransactionHelper(string connectionString)
        {
            sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();
        }

        public void BeginTransaction(string connectionString)
        {
            sqlConnection = new SqlConnection(connectionString);
            if (sqlConnection.State != System.Data.ConnectionState.Open)
            {
                sqlConnection.Open();
            }

            sqlTransaction = sqlConnection.BeginTransaction();
        }

        public void BeginTransaction()
        {
            if (sqlConnection.State != System.Data.ConnectionState.Open)
            {
                sqlConnection.Open();
            }

            sqlTransaction = sqlConnection.BeginTransaction();
        }

        public async Task BeginTransactionAsync(string connectionString)
        {
            sqlConnection = new SqlConnection(connectionString);
            if (sqlConnection.State != System.Data.ConnectionState.Open)
            {
                await sqlConnection.OpenAsync();
            }

            sqlTransaction = sqlConnection.BeginTransaction();
        }

        public async Task BeginTransactionAsync()
        {
            if (sqlConnection.State != System.Data.ConnectionState.Open)
            {
                await sqlConnection.OpenAsync();
            }

            sqlTransaction = sqlConnection.BeginTransaction();
        }

        public void CommitTransaction()
        {
            if (sqlTransaction != null)
            {
                sqlTransaction.Commit();
                sqlTransaction.Dispose();
                sqlTransaction = null;
            }

            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                sqlConnection.Close();
            }
        }

        public async Task CommitTransactionAsync()
        {
            if (sqlTransaction != null)
            {
                await sqlTransaction.CommitAsync();
                await sqlTransaction.DisposeAsync();
                sqlTransaction = null;
            }

            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                await sqlConnection.CloseAsync();
            }
        }
        public void RollbackTransaction()
        {
            if (sqlTransaction != null)
            {
                sqlTransaction.Rollback();
                sqlTransaction.Dispose();
                sqlTransaction = null;
            }

            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                sqlConnection.Close();
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (sqlTransaction != null)
            {
                await sqlTransaction.RollbackAsync();
                await sqlTransaction.DisposeAsync();
                sqlTransaction = null;
            }

            if (sqlConnection.State == System.Data.ConnectionState.Open)
            {
                await sqlConnection.CloseAsync();
            }
        }

        public void Dispose()
        {
            if (!disposed)
            {
                sqlTransaction?.Dispose();
                sqlConnection?.Dispose();
                disposed = true;
                GC.SuppressFinalize(this);
            }
        }

    }
}
