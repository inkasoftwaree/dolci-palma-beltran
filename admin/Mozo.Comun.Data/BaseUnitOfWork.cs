using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Mozo.Comun.IData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using System.Transactions;

namespace Mozo.Comun.Data
{
    public class BaseUnitOfWork : IBaseUnitOfWork, IDisposable
    {
        public static Dictionary<string, string> Operators;

        private readonly bool _clearInjection;

        private IDbContext _ctx;

        private string _schema;

        private bool _disposed;

        private IDbContextTransaction _transaction;


        private string CommandText(string commandText)
        {


            if (commandText.IndexOf(".") > -1)
            {
                return commandText;
            }
            else
            {
                return _schema + commandText;
            }
        }

        protected IDbConnection Connection
        {
            get
            {
                return RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database);
            }
        }

        public IContext Context
        {
            get;
            set;
        }

        protected IDbTransaction Transaction
        {
            get
            {
                IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
                if (currentTransaction == null)
                {
                    return null;
                }
                return DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
            }
        }

        static BaseUnitOfWork()
        {
            BaseUnitOfWork.Operators = new Dictionary<string, string>()
            {
                { "SELECT ", "--SELECT--" },
                { "WHERE ", "--WHERE--" },
                { "DROP ", "--DROP--" },
                { "EXECUTE ", "--EXECUTE--" },
                { "EXEC ", "--EXEC--" },
                { "dbo.", "--dbo.--" },
                { "sys.", "--sys.--" },
                { "DELETE ", "--DELETE--" },
                { "TRUNCATE ", "--TRUNCATE--" },
                { "FROM ", "--FROM--" },
                { "HAVING ", "--HAVING--" },
                { "INSERT ", "--INSERT--" },
                { "UPDATE ", "--UPDATE--" },
                { "CREATE ", "--CREATE--" },
                { "GRANT ", "--GRANT--" }
            };

        }

        public BaseUnitOfWork(IDbContext ctx, bool clearInjection = true, string schema = null)
        {
            this._ctx = ctx;
            this._disposed = false;
            this._clearInjection = clearInjection;

            if (schema != null)
            {
                this._schema = schema + ".";
            }
            //Obtener usuario
            //var claimsIdentity =HttpWebRequest.DefaultWebProxy.Credentials;// RequestContext.Principal.Identity;
            //ClaimsPrincipal identity =  context.Principal;
            //Context.CoUsuario
        }

        private async void AsyncSaveAudit()
        {
            await Task.Run(() => this._ctx.SaveAudit());
        }

        public void BeginTransaction(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        {
            if (RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).State != ConnectionState.Open)
            {
                RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).Open();
            }
            this._transaction = RelationalDatabaseFacadeExtensions.BeginTransaction(this._ctx.Database, isolationLevel);
        }

        public bool Commit()
        {
            DbTransaction dbTransaction = null;
            IDbContextTransaction dbContextTransaction = this._transaction;
            if (dbContextTransaction != null)
            {
                dbTransaction = DbContextTransactionExtensions.GetDbTransaction(dbContextTransaction);
            }
            else
            {
                dbTransaction = null;
            }
            if (dbTransaction == null)
            {
                return false;
            }
            this._transaction.Commit();
            return true;
        }

        private object CustomValue(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }
            if (!this._clearInjection || !(value is String))
            {
                return value;
            }
            return this.MultipleReplace(value.ToString());
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (this._disposed)
            {
                return;
            }
            if (disposing)
            {
                try
                {
                    if (this._ctx != null && RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).State == ConnectionState.Open)
                    {
                        RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).Close();
                    }
                    if (this.Transaction != null)
                    {
                        this.Transaction.Dispose();
                    }
                }
                catch (ObjectDisposedException objectDisposedException)
                {
                }
                IDbContext dbContext = this._ctx;
                if (dbContext != null)
                {
                    dbContext.Dispose();
                }
                else
                {
                }
                this._ctx = null;
            }
            this._disposed = true;
        }


        protected int ExecuteNonQuery(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            return this.ExecuteNonQuery(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        }

        protected int ExecuteNonQuery(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            int num;
            DbTransaction dbTransaction;
            using (DbCommand dbCommand = RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).CreateCommand())
            {
                if (dbCommand.Connection.State != ConnectionState.Open)
                {
                    RelationalDatabaseFacadeExtensions.OpenConnection(this._ctx.Database);
                }
                if (this._transaction != null)
                {
                    DbCommand dbCommand1 = dbCommand;
                    IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
                    if (currentTransaction != null)
                    {
                        dbTransaction = DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
                    }
                    else
                    {
                        dbTransaction = null;
                    }
                    dbCommand1.Transaction = dbTransaction;
                }
                dbCommand.Parameters.Clear();
                dbCommand.CommandText = this.CommandText(sqlText);
                dbCommand.CommandType = commandType;
                DbCommand dbCommand2 = dbCommand;
                int? nullable = commandTimeout;
                dbCommand2.CommandTimeout = (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
                if (parameters != null && parameters.Length != 0)
                {
                    Parameter[] parameterArray = parameters;
                    for (int i = 0; i < (int)parameterArray.Length; i++)
                    {
                        Parameter parameter = parameterArray[i];
                        IDbDataParameter name = dbCommand.CreateParameter();
                        name.ParameterName = parameter.Name;
                        name.Value = this.CustomValue(parameter.Value);
                        name.Direction = parameter.Direction;
                        name.Size = parameter.Size;
                        dbCommand.Parameters.Add(name);
                    }
                }
                num = dbCommand.ExecuteNonQuery();
                parameters = this.OutParameters(dbCommand.Parameters, parameters);
                dbCommand.Parameters.Clear();
            }
            return num;
        }

        protected IEnumerable<T> ExecuteReader<T>(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            return this.ExecuteReader<T>(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        }
        protected T ExecuteReaderOne<T>(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            IEnumerable<T> r = this.ExecuteReader<T>(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
            return r.FirstOrDefault();
        }


        protected IEnumerable<T> ExecuteReader<T>(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            DbTransaction dbTransaction;
            List<T> ts = new List<T>();
            using (DbCommand dbCommand = RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).CreateCommand())
            {
                if (dbCommand.Connection.State != ConnectionState.Open)
                {
                    RelationalDatabaseFacadeExtensions.OpenConnection(this._ctx.Database);
                }
                if (this._transaction != null)
                {
                    DbCommand dbCommand1 = dbCommand;
                    IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
                    if (currentTransaction != null)
                    {
                        dbTransaction = DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
                    }
                    else
                    {
                        dbTransaction = null;
                    }
                    dbCommand1.Transaction = dbTransaction;
                }
                dbCommand.Parameters.Clear();
                dbCommand.CommandText = this.CommandText(sqlText);
                dbCommand.CommandType = commandType;
                DbCommand dbCommand2 = dbCommand;
                int? nullable = commandTimeout;
                dbCommand2.CommandTimeout = (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
                if (parameters != null && parameters.Length != 0)
                {
                    Parameter[] parameterArray = parameters;
                    for (int i = 0; i < (int)parameterArray.Length; i++)
                    {
                        Parameter parameter = parameterArray[i];
                        IDbDataParameter name = dbCommand.CreateParameter();
                        name.ParameterName = parameter.Name;
                        name.Value = this.CustomValue(parameter.Value);
                        name.Direction = parameter.Direction;
                        name.Size = parameter.Size;
                        dbCommand.Parameters.Add(name);
                    }
                }
                using (DbDataReader dbDataReaders = dbCommand.ExecuteReader())
                {
                    if (dbDataReaders.HasRows)
                    {
                        int fieldCount = dbDataReaders.FieldCount;
                        Dictionary<int, string> nums = new Dictionary<int, string>();
                        for (int j = 0; j < fieldCount; j++)
                        {
                            nums.Add(j, dbDataReaders.GetName(j));
                        }
                        object[] objArray = new Object[fieldCount];
                        while (dbDataReaders.Read())
                        {
                            dbDataReaders.GetValues(objArray);
                            T t = Activator.CreateInstance<T>();
                            foreach (PropertyInfo runtimeProperty in t.GetType().GetRuntimeProperties())
                            {
                                foreach (KeyValuePair<int, string> num in nums)
                                {
                                    if (runtimeProperty.Name.ToUpper() != num.Value.ToUpper())
                                    {
                                        continue;
                                    }
                                    object obj = objArray[num.Key];
                                    if (obj.GetType() == typeof(DBNull))
                                    {
                                        continue;
                                    }
                                    Type propertyType = runtimeProperty.PropertyType;
                                    var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
                                    obj = Convert.ChangeType(obj, targetType);
                                    runtimeProperty.SetValue(t, obj, null);
                                }
                            }
                            ts.Add(t);
                        }
                    }
                }
                parameters = this.OutParameters(dbCommand.Parameters, parameters);
                dbCommand.Parameters.Clear();
            }
            return ts;
        }
        private static bool IsNullableType(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
        }
        protected T ExecuteScalar<T>(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            return this.ExecuteScalar<T>(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        }

        protected T ExecuteScalar<T>(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            T t;
            DbTransaction dbTransaction;
            using (DbCommand dbCommand = RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).CreateCommand())
            {
                if (dbCommand.Connection.State != ConnectionState.Open)
                {
                    RelationalDatabaseFacadeExtensions.OpenConnection(this._ctx.Database);
                }
                if (this._transaction != null)
                {
                    DbCommand dbCommand1 = dbCommand;
                    IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
                    if (currentTransaction != null)
                    {
                        dbTransaction = DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
                    }
                    else
                    {
                        dbTransaction = null;
                    }
                    dbCommand1.Transaction = dbTransaction;
                }
                dbCommand.Parameters.Clear();
                dbCommand.CommandText = this.CommandText(sqlText);
                dbCommand.CommandType = commandType;
                DbCommand dbCommand2 = dbCommand;
                int? nullable = commandTimeout;
                dbCommand2.CommandTimeout = (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
                if (parameters != null && parameters.Length != 0)
                {
                    Parameter[] parameterArray = parameters;
                    for (int i = 0; i < (int)parameterArray.Length; i++)
                    {
                        Parameter parameter = parameterArray[i];
                        IDbDataParameter name = dbCommand.CreateParameter();
                        name.ParameterName = parameter.Name;
                        name.Value = this.CustomValue(parameter.Value);
                        name.Direction = parameter.Direction;
                        name.Size = parameter.Size;
                        dbCommand.Parameters.Add(name);
                    }
                }
                t = (T)dbCommand.ExecuteScalar();
                parameters = this.OutParameters(dbCommand.Parameters, parameters);
                dbCommand.Parameters.Clear();
            }
            return t;
        }

        protected int ExecuteSqlCommand(string sqlText, Parameter[] onlyInputParameters, int? commandTimeout = null)
        {
            if (onlyInputParameters != null)
            {
                sqlText = String.Format("{0} {1}", (object)sqlText, this.FormatParameters(onlyInputParameters));
            }
            return RelationalDatabaseFacadeExtensions.ExecuteSqlCommand(this._ctx.Database, sqlText, Array.Empty<object>());
        }

        protected async Task<int> ExecuteSqlCommandAsync(string sqlText, Parameter[] onlyInputParameters, int? commandTimeout = null)
        {
            if (onlyInputParameters != null)
            {
                sqlText = String.Format("{0} {1}", (object)sqlText, this.FormatParameters(onlyInputParameters));
            }
            DatabaseFacade database = this._ctx.Database;
            return await RelationalDatabaseFacadeExtensions.ExecuteSqlCommandAsync(database, sqlText, new CancellationToken());
        }

        protected string ExecuteXmlReader(string sqlText, ref Parameter[] parameters, int? commandTimeout = null)
        {
            return this.ExecuteXmlReader(sqlText, CommandType.StoredProcedure, ref parameters, commandTimeout);
        }

        protected string ExecuteXmlReader(string sqlText, CommandType commandType, ref Parameter[] parameters, int? commandTimeout = null)
        {
            string str;
            DbTransaction dbTransaction;
            StringBuilder stringBuilder = new StringBuilder();
            using (DbCommand dbCommand = RelationalDatabaseFacadeExtensions.GetDbConnection(this._ctx.Database).CreateCommand())
            {
                if (dbCommand.Connection.State != ConnectionState.Open)
                {
                    RelationalDatabaseFacadeExtensions.OpenConnection(this._ctx.Database);
                }
                if (this._transaction != null)
                {
                    DbCommand dbCommand1 = dbCommand;
                    IDbContextTransaction currentTransaction = this._ctx.Database.CurrentTransaction;
                    if (currentTransaction != null)
                    {
                        dbTransaction = DbContextTransactionExtensions.GetDbTransaction(currentTransaction);
                    }
                    else
                    {
                        dbTransaction = null;
                    }
                    dbCommand1.Transaction = dbTransaction;
                }
                dbCommand.Parameters.Clear();
                dbCommand.CommandText = this.CommandText(sqlText);
                dbCommand.CommandType = commandType;
                DbCommand dbCommand2 = dbCommand;
                int? nullable = commandTimeout;
                dbCommand2.CommandTimeout = (nullable.HasValue ? nullable.GetValueOrDefault() : dbCommand.CommandTimeout);
                if (parameters != null && parameters.Length != 0)
                {
                    Parameter[] parameterArray = parameters;
                    for (int i = 0; i < (int)parameterArray.Length; i++)
                    {
                        Parameter parameter = parameterArray[i];
                        IDbDataParameter name = dbCommand.CreateParameter();
                        name.ParameterName = parameter.Name;
                        name.Value = this.CustomValue(parameter.Value);
                        name.Direction = parameter.Direction;
                        name.Size = parameter.Size;
                        dbCommand.Parameters.Add(name);
                    }
                }
                using (DbDataReader dbDataReaders = dbCommand.ExecuteReader())
                {
                    if (dbDataReaders.HasRows)
                    {
                        while (dbDataReaders.Read())
                        {
                            if (dbDataReaders.GetValue(0).GetType() == typeof(DBNull))
                            {
                                continue;
                            }
                            stringBuilder.Append((String)dbDataReaders.GetValue(0));
                        }
                    }
                    else
                    {
                        dbCommand.Parameters.Clear();
                        str = null;
                        return str;
                    }
                }
                parameters = this.OutParameters(dbCommand.Parameters, parameters);
                dbCommand.Parameters.Clear();
                return stringBuilder.ToString();
            }
            return str;
        }

        private string FormatParameters(Parameter[] para)
        {
            StringBuilder stringBuilder = new StringBuilder();
            Parameter[] parameterArray = para;
            for (int i = 0; i < (int)parameterArray.Length; i++)
            {
                Parameter parameter = parameterArray[i];
                if (parameter.Value == null)
                {
                    stringBuilder.Append(String.Format("{0} = {1},", (object)parameter.Name, "null"));
                }
                else if (parameter.Value is String)
                {
                    string str = parameter.Value.ToString();
                    string str1 = (this._clearInjection ? this.MultipleReplace(str) : str);
                    stringBuilder.Append(String.Format("{0} = N'{1}',", (object)parameter.Name, str1.Replace("'", "''")));
                }
                else if (parameter.Value is DateTime)
                {
                    string name = parameter.Name;
                    DateTime dateTime = Convert.ToDateTime(parameter.Value);
                    stringBuilder.Append(String.Format("{0} = N'{1}',", (object)name, dateTime.ToString("yyyy-MM-dd HH:mm:ss")));
                }
                else if (parameter.Value is Int32 || parameter.Value is Int64 || parameter.Value is Int16)
                {
                    stringBuilder.Append(string.Format("{0} = {1},", (object)parameter.Name, parameter.Value));
                }
                else if (!(parameter.Value is bool))
                {
                    string str2 = parameter.Value.ToString().Replace("'", "''");
                    stringBuilder.Append(String.Format("{0} = N'{1}',", (object)parameter.Name, str2));
                }
                else
                {
                    bool value = (Boolean)parameter.Value;
                    stringBuilder.Append(String.Format("{0} = {1},", (object)parameter.Name, (value ? 1 : 0)));
                }
            }
            return stringBuilder.ToString().TrimEnd(new Char[] { ',' });
        }

        private string MultipleReplace(string text)
        {
            return BaseUnitOfWork.Operators.Keys.Where<string>(new Func<string, bool>(text.Contains)).Aggregate<string, string>(text, (string current, string textToReplace) => current.Replace(textToReplace, BaseUnitOfWork.Operators[textToReplace]));
        }

        private Parameter[] OutParameters(DbParameterCollection cmdParameters, Parameter[] parameters)
        {
            if (parameters != null && parameters.Length != 0)
            {
                foreach (object cmdParameter in cmdParameters)
                {
                    IDataParameter value = (IDataParameter)cmdParameter;
                    if (value.Direction != ParameterDirection.InputOutput && value.Direction != ParameterDirection.Output)
                    {
                        continue;
                    }
                    parameters.First<Parameter>((Parameter x) => x.Name == value.ParameterName).Value = value.Value;
                }
                parameters = ((IEnumerable<Parameter>)parameters).Where<Parameter>((Parameter x) =>
                {
                    if (x.Direction == ParameterDirection.InputOutput)
                    {
                        return true;
                    }
                    return x.Direction == ParameterDirection.Output;
                }).ToArray<Parameter>();
            }
            return parameters;
        }

        public void Rollback()
        {
            if (DbContextTransactionExtensions.GetDbTransaction(this._transaction) == null)
            {
                return;
            }
            this._transaction.Rollback();
        }

        public int Save()
        {
            bool flag;
            int num;
            string message;
            do
            {
                try
                {
                    num = this._ctx.SaveChanges();
                }
                catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
                {
                    flag = true;
                    EntityEntry entityEntry = dbUpdateConcurrencyException.Entries.Single<EntityEntry>();
                    entityEntry.OriginalValues.SetValues(entityEntry.GetDatabaseValues());
                    continue;
                }
                catch (DbUpdateException dbUpdateException2)
                {
                    DbUpdateException dbUpdateException = dbUpdateException2;
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.AppendLine(String.Concat("DbUpdateException error details - ", dbUpdateException.Message));
                    StringBuilder stringBuilder1 = stringBuilder;
                    DbUpdateException dbUpdateException1 = dbUpdateException;
                    if (dbUpdateException1 != null)
                    {
                        Exception innerException = dbUpdateException1.InnerException;
                        if (innerException != null)
                        {
                            message = innerException.Message;
                        }
                        else
                        {
                            message = null;
                        }
                    }
                    else
                    {
                        message = null;
                    }
                    stringBuilder1.AppendLine(message);
                    foreach (EntityEntry entry in dbUpdateException.Entries)
                    {
                        stringBuilder.AppendLine(String.Format("Entity of type {0} in state {1} could not be updated", (object)entry.Entity.GetType().Name, entry.State));
                    }
                    throw new Exception(stringBuilder.ToString(), dbUpdateException);
                }
                catch
                {
                    throw;
                }
                return num;
            }
            while (flag);
            return 0;
        }

        public int Save(string jsonAuthN)
        {
            this._ctx.SaveChanges(jsonAuthN);
            int num = this.Save();
            if (num <= 0)
            {
                return num;
            }
            this.AsyncSaveAudit();
            return num;
        }

        //public async Task<int> SaveAsync()
        //{
        //    BaseUnitOfWork.<SaveAsync> d__15 variable = new BaseUnitOfWork.< SaveAsync > d__15();
        //    variable.<> 4__this = this;
        //    variable.<> t__builder = AsyncTaskMethodBuilder<int>.Create();
        //    variable.<> 1__state = -1;
        //    variable.<> t__builder.Start < BaseUnitOfWork.< SaveAsync > d__15 > (ref variable);
        //    return variable.<> t__builder.Task;
        //}


        //public async Task<int> SaveAsync(string jsonAuthN)
        //{
        //    await this._ctx.SaveChangesAsync(jsonAuthN);
        //    int num = await this.SaveAsync();
        //    if (num > 0)
        //    {
        //        this.AsyncSaveAudit();
        //    }
        //    return num;
        //}


        public async Task<int> SaveAsync()
        {
            return -3000;
        }


        public async Task<int> SaveAsync(string jsonAuthN)
        {
            await this._ctx.SaveChangesAsync(jsonAuthN);
            int num = await this.SaveAsync();
            if (num > 0)
            {
                this.AsyncSaveAudit();
            }
            return num;
        }

    }
}
