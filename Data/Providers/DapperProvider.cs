using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Timesheet.Data.Providers;

public interface IDapperProvider
{
    Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null, CommandType commandType = CommandType.Text);
    Task<T?> QuerySingleOrDefaultAsync<T>(string sql, object? parameters = null, CommandType commandType = CommandType.Text);
    Task<int> ExecuteAsync(string sql, object? parameters = null, CommandType commandType = CommandType.Text);
}

public class DapperProvider : IDapperProvider
{
    Task<int> IDapperProvider.ExecuteAsync(string sql, object? parameters, CommandType commandType)
    {
        throw new NotImplementedException();
    }

    Task<IEnumerable<T>> IDapperProvider.QueryAsync<T>(string sql, object? parameters, CommandType commandType)
    {
        throw new NotImplementedException();
    }

    Task<T?> IDapperProvider.QuerySingleOrDefaultAsync<T>(string sql, object? parameters, CommandType commandType) where T : default
    {
        throw new NotImplementedException();
    }
}

