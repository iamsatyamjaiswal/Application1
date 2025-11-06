//===============================================================================
// Creatred By :  Navin Kumar
// Created Date : 18-Mar_2016
//===============================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Xml;
using System.Data.SqlClient;

namespace BoomiWebUI.DataObject
{

    public class SqlHelper : IDisposable
    {

        #region " Private Members "

        private SqlConnection _connection;
        private SqlTransaction _transaction;
        private bool _disposed;
        #endregion

        #region " Constructors "

        private SqlHelper()
        {
            _disposed = false;
        }

        public SqlHelper(string ConnectionString)
            : this()
        {
            _connection = new SqlConnection(ConnectionString);
        }

        #endregion

        #region " Private Methods "

        private SqlCommand GetNewCommand(string SqlCommand, CommandType SqlType)
        {
            SqlCommand cmd = new SqlCommand();

            OpenConnection();
            cmd.CommandText = SqlCommand;
            cmd.CommandType = SqlType;
            cmd.Connection = _connection;
            cmd.CommandTimeout = 0;

            // Apply transaction if required
            if (this.IsTransaction)
            {
                cmd.Transaction = _transaction;
            }

            return cmd;
        }

        private SqlCommand GetNewCommand(string SqlProcedureName, ref SqlParameter[] SqlParameters)
        {
            SqlCommand cmd;

            cmd = GetNewCommand(SqlProcedureName, CommandType.StoredProcedure);

            if ((SqlParameters != null) && SqlParameters.Length > 0)
            {
                foreach (SqlParameter param in SqlParameters)
                {
                    cmd.Parameters.Add(param);
                }
            }

            return cmd;
        }

        private void OpenConnection()
        {
            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }

        private void CloseConnection()
        {
            if (!this.IsTransaction)
            {
                _connection.Close();
                SqlConnection.ClearPool(_connection);
            }
        }

        private int ExecuteNonQuery(ref SqlCommand cmd)
        {
            try
            {
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                CloseConnection();
                cmd.Dispose();
                cmd = null;
            }
        }

        private SqlDataReader ExecuteReader(ref SqlCommand cmd)
        {
            try
            {
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            finally
            {
                cmd.Dispose();
                cmd = null;
            }
        }

        private object ExecuteScalar(ref SqlCommand cmd)
        {
            try
            {
                return cmd.ExecuteScalar();
            }
            finally
            {
                CloseConnection();
                cmd.Dispose();
                cmd = null;
            }
        }

        private XmlReader ExecuteXmlReader(ref SqlCommand cmd)
        {
            try
            {
                return cmd.ExecuteXmlReader();
            }
            finally
            {
                CloseConnection();
                cmd.Dispose();
                cmd = null;
            }
        }

        private DataTable ExecuteDataTable(ref SqlDataAdapter adptr)
        {
            DataTable tbl = new DataTable();

            try
            {
                adptr.Fill(tbl);
                return tbl;
            }
            finally
            {
                CloseConnection();
                adptr.Dispose();
                adptr = null;
                tbl.Dispose();
                tbl = null;
            }
        }

        private DataSet ExecuteDataSet(ref SqlDataAdapter adptr)
        {
            DataSet ds = new DataSet();

            try
            {
                adptr.Fill(ds);
                return ds;
            }
            finally
            {
                CloseConnection();
                adptr.Dispose();
                adptr = null;
                ds.Dispose();
                ds = null;
            }
        }

        #endregion

        #region " Public Properties "

        public string ConnectionString
        {
            // Current Connection String
            get { return _connection.ConnectionString; }
        }

        public bool IsTransaction
        {
            // Is a transaction active not
            get
            {
                if (_transaction == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        #endregion

        #region " Public Methods "

        public int ExecuteNonQuery(string SqlCommand, CommandType SqlType)
        {
            SqlCommand cmd = GetNewCommand(SqlCommand, SqlType);
            return ExecuteNonQuery(ref cmd);
        }

        public int ExecuteNonQuery(string SqlProcedureName, ref SqlParameter[] SqlParameters)
        {
            SqlCommand cmd = GetNewCommand(SqlProcedureName, ref SqlParameters);
            return ExecuteNonQuery(ref cmd);
        }

        public SqlDataReader ExecuteReader(string SqlCommand, CommandType SqlType)
        {
            SqlCommand cmd = GetNewCommand(SqlCommand, SqlType);
            return ExecuteReader(ref cmd);
        }

        public SqlDataReader ExecuteReader(string SqlProcedureName, ref SqlParameter[] SqlParameters)
        {
            SqlCommand cmd = GetNewCommand(SqlProcedureName, ref SqlParameters);
            return ExecuteReader(ref cmd);
        }

        public object ExecuteScalar(string SqlCommand, CommandType SqlType)
        {
            SqlCommand cmd = GetNewCommand(SqlCommand, SqlType);
            return ExecuteScalar(ref cmd);
        }

        public object ExecuteScalar(string SqlProcedureName, ref SqlParameter[] SqlParameters)
        {
            SqlCommand cmd = GetNewCommand(SqlProcedureName, ref SqlParameters);
            return ExecuteScalar(ref cmd);
        }

        public XmlReader ExecuteXmlReader(string SqlCommand, CommandType SqlType)
        {
            SqlCommand cmd = GetNewCommand(SqlCommand, SqlType);
            return ExecuteXmlReader(ref cmd);
        }

        public XmlReader ExecuteXmlReader(string SqlProcedureName, ref SqlParameter[] SqlParameters)
        {
            SqlCommand cmd = GetNewCommand(SqlProcedureName, ref SqlParameters);
            return ExecuteXmlReader(ref cmd);
        }

        public DataTable ExecuteDataTable(string SqlCommand, CommandType SqlType)
        {
            SqlCommand cmd = GetNewCommand(SqlCommand, SqlType);
            SqlDataAdapter SqlAdapter = new SqlDataAdapter(cmd);
            return ExecuteDataTable(ref SqlAdapter);
        }

        public DataTable ExecuteDataTable(string SqlProcedureName, ref SqlParameter[] SqlParameters)
        {
            SqlCommand cmd = GetNewCommand(SqlProcedureName, ref SqlParameters);
            SqlDataAdapter SqlAdapter = new SqlDataAdapter(cmd);

            return ExecuteDataTable(ref SqlAdapter);
        }

        public DataSet ExecuteDataSet(string SqlCommand, CommandType SqlType)
        {
            SqlCommand cmd = GetNewCommand(SqlCommand, SqlType);
            SqlDataAdapter SqlAdapter = new SqlDataAdapter(cmd);
            return ExecuteDataSet(ref SqlAdapter);
        }

        public DataSet ExecuteDataSet(string SqlProcedureName, ref SqlParameter[] SqlParameters)
        {
            SqlCommand cmd = GetNewCommand(SqlProcedureName, ref SqlParameters);
            SqlDataAdapter SqlAdapter = new SqlDataAdapter(cmd);
            return ExecuteDataSet(ref SqlAdapter);
        }

        // Refreshes all the resources and prepares SqlHelper for another execution
        public void Refresh(string ConnectionString)
        {
            _disposed = false;

            try
            {
                // Rollback current transaction
                if (this.IsTransaction)
                {
                    _transaction.Rollback();
                }
                _connection.Close();

                // Error while rolling back
            }
            catch (Exception ex)
            {
                _connection.Close();
                throw;

            }
            finally
            {
                if ((_transaction != null))
                {
                    _transaction.Dispose();
                    _transaction = null;
                }

                if ((_connection != null))
                {
                    _connection.Dispose();
                    _connection = null;
                }

                _connection = new SqlConnection(ConnectionString);
                // Get a new connection
            }
        }

        public bool BeginTransaction()
        {
            // If transaction already exists, nothing happens else a transaction is created
            if (!this.IsTransaction)
            {
                OpenConnection();
                _transaction = _connection.BeginTransaction();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CommitTransaction()
        {
            // Commit the transaction if it exists else nothing happens
            try
            {
                if (this.IsTransaction)
                {
                    _transaction.Commit();
                    return true;
                }
                else
                {
                    return false;
                }

            }
            finally
            {
                if ((_transaction != null))
                {
                    _transaction.Dispose();
                    _transaction = null;
                }
                CloseConnection();
            }
        }

        public bool RollBackTransaction()
        {
            // Rollback transaction is it exists else nothing happens
            try
            {
                if (this.IsTransaction)
                {
                    _transaction.Rollback();
                    return true;
                }
                else
                {
                    return false;
                }

            }
            finally
            {
                if ((_transaction != null))
                {
                    _transaction.Dispose();
                    _transaction = null;
                }
                CloseConnection();
            }
        }

        #endregion

        #region " IDisposable Implementation "

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            try
            {
                // Rollback current transaction
                if (this.IsTransaction)
                {
                    _transaction.Rollback();
                }
                _connection.Close();

                // Error while rolling back
            }
            catch
            {
                ///_connection.Close();
                throw;

            }
            finally
            {
                if ((_transaction != null))
                {
                    _transaction.Dispose();
                    _transaction = null;
                }

                if ((_connection != null))
                {
                    _connection.Dispose();
                    _connection = null;
                }

                _disposed = true;
                GC.SuppressFinalize(this);
            }
        }

        ~SqlHelper()  // destructor
        {
            this.Dispose();
        }



        #endregion

    }

}
