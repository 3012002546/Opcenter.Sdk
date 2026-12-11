using System.Collections.Concurrent;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal static class NavigationProjection
{
    private static readonly object HookLock = new();
    private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, string>> Projections =
        new(StringComparer.Ordinal);

    internal static void Register(string table, string column, string property)
    {
        if (!column.Contains('.'))
        {
            return;
        }

        Register(table, column, property, "[", "]");
        Register(table, column, property, "`", "`");
    }

    internal static void RegisterQueryableHook()
    {
        lock (HookLock)
        {
            var hook = (Action<object>)Attach;
            if (StaticConfig.CompleteQueryableFunc?.GetInvocationList().Contains(hook) != true)
            {
                StaticConfig.CompleteQueryableFunc += hook;
            }
        }
    }

    private static void Register(string table, string column, string property, string open, string close)
    {
        string Quote(string name) => open + name.Replace(close, close + close, StringComparison.Ordinal) + close;

        var tableName = string.Join(".", table.Split('.').Select(Quote));
        var splitColumn = string.Join(".", column.Split('.').Select(Quote));
        var projection = $"{splitColumn} AS {Quote(property)}";
        Projections.GetOrAdd(tableName, _ => new ConcurrentDictionary<string, string>(StringComparer.Ordinal))
            .TryAdd(projection, Quote(column));
    }

    private static void Attach(object queryable)
    {
        // In 5.1.4.167 Includes creates an object query for the related rows.
        if (queryable is not ISugarQueryable<object> query)
        {
            return;
        }

        var config = query.Context.CurrentConnectionConfig;
        if (config.ConfigureExternalServices.ReflectionInoCacheService is not OwnedEntityMetadataCache
            || config.AopEvents?.OnExecutingChangeSql?.Target is ProjectionRewriter)
        {
            return;
        }

        lock (HookLock)
        {
            var events = config.AopEvents ??= new AopEvents();
            if (events.OnExecutingChangeSql?.Target is not ProjectionRewriter)
            {
                events.OnExecutingChangeSql = new ProjectionRewriter(events.OnExecutingChangeSql).Rewrite;
            }
        }
    }

    private static string RewriteColumns(string sql)
    {
        const string select = "SELECT ";
        const string from = " FROM ";
        if (!sql.StartsWith(select, StringComparison.OrdinalIgnoreCase))
        {
            return sql;
        }

        var fromStart = sql.IndexOf(from, select.Length, StringComparison.OrdinalIgnoreCase);
        if (fromStart < 0)
        {
            return sql;
        }

        var tableStart = fromStart + from.Length;
        var whereStart = sql.IndexOf(" WHERE", tableStart, StringComparison.OrdinalIgnoreCase);
        if (whereStart < 0 || !Projections.TryGetValue(sql[tableStart..whereStart].Trim(), out var replacements))
        {
            return sql;
        }

        // Match exact generated projections and return the physical reader column name.
        var columns = sql[select.Length..fromStart].Split(',');
        var changed = false;
        for (var i = 0; i < columns.Length; i++)
        {
            if (replacements.TryGetValue(columns[i].Trim(), out var column))
            {
                columns[i] = column;
                changed = true;
            }
        }

        return changed ? sql[..select.Length] + string.Join(",", columns) + sql[fromStart..] : sql;
    }

    private sealed class ProjectionRewriter
    {
        private readonly Func<string, SugarParameter[], KeyValuePair<string, SugarParameter[]>>? _previous;

        internal ProjectionRewriter(Func<string, SugarParameter[], KeyValuePair<string, SugarParameter[]>>? previous)
        {
            _previous = previous;
        }

        internal KeyValuePair<string, SugarParameter[]> Rewrite(string sql, SugarParameter[] parameters)
        {
            var rewritten = RewriteColumns(sql);
            return _previous?.Invoke(rewritten, parameters) ?? new(rewritten, parameters);
        }
    }
}
