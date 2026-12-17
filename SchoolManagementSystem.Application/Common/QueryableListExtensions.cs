using System.Linq.Expressions;
using System.Reflection;

namespace SchoolManagementSystem.Application.Common;

/// <summary>
/// Sorting and paging for list endpoints fed by the shared app-table.
/// The table sends Page 0-based, SortColumn as the PascalCase column field
/// (e.g. "StudentName") and SortDirection "asc"/"desc".
/// </summary>
public static class QueryableListExtensions
{
    /// <summary>
    /// Orders by the requested column when <typeparamref name="T"/> has a sortable
    /// property of that name; otherwise returns the query unchanged (keeping any
    /// default order applied earlier). Call it on the projected (response) query,
    /// before <see cref="ApplyPaging{T}"/>.
    /// </summary>
    public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string? sortColumn, string? sortDirection)
    {
        if (string.IsNullOrWhiteSpace(sortColumn)) return query;

        var property = typeof(T).GetProperty(
            sortColumn.Trim(),
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (property is null || !property.CanRead || !IsSortableType(property.PropertyType))
            return query;

        // When the query ends in Select(x => new T { ... }), only members set in that
        // projection can be translated to SQL; anything else (computed or unset) is ignored.
        var boundMembers = ProjectedMembers<T>(query.Expression);
        if (boundMembers is not null && !boundMembers.Contains(property.Name))
            return query;
        if (boundMembers is null && property.SetMethod is null)
            return query; // computed property on an entity/DTO: not translatable

        var descending = string.Equals(sortDirection?.Trim(), "desc", StringComparison.OrdinalIgnoreCase);
        var parameter = Expression.Parameter(typeof(T), "x");
        var ordered = OrderBy(query, Expression.Property(parameter, property), parameter, property.PropertyType,
            descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy));

        // Stable tie-break so equal values never shuffle between pages
        var idProperty = typeof(T).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
        if (idProperty is not null && idProperty != property && IsSortableType(idProperty.PropertyType)
            && (boundMembers is null || boundMembers.Contains(idProperty.Name)))
        {
            ordered = OrderBy(ordered, Expression.Property(parameter, idProperty), parameter, idProperty.PropertyType,
                nameof(Queryable.ThenBy));
        }

        return ordered;
    }

    /// <summary>0-based paging; a PageSize of 0 or less returns every row.</summary>
    public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, PagedRequest pagedRequest)
    {
        if (pagedRequest.PageSize <= 0) return query;
        return query.Skip(Math.Max(0, pagedRequest.Page) * pagedRequest.PageSize).Take(pagedRequest.PageSize);
    }

    private static IOrderedQueryable<T> OrderBy<T>(IQueryable<T> source, Expression body, ParameterExpression parameter,
        Type keyType, string method)
    {
        var lambda = Expression.Lambda(body, parameter);
        var call = Expression.Call(typeof(Queryable), method, new[] { typeof(T), keyType },
            source.Expression, Expression.Quote(lambda));
        return (IOrderedQueryable<T>)source.Provider.CreateQuery<T>(call);
    }

    private static bool IsSortableType(Type type)
    {
        var t = Nullable.GetUnderlyingType(type) ?? type;
        return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) || t == typeof(Guid)
            || t == typeof(DateTime) || t == typeof(DateTimeOffset) || t == typeof(TimeSpan)
            || t == typeof(DateOnly) || t == typeof(TimeOnly);
    }

    /// <summary>Names set by the outermost Select(x => new T { ... }), or null if there is none.</summary>
    private static HashSet<string>? ProjectedMembers<T>(Expression expression)
    {
        var current = expression;
        while (current is MethodCallExpression call)
        {
            if (call.Method.DeclaringType == typeof(Queryable) && call.Method.Name == nameof(Queryable.Select)
                && call.Arguments.Count == 2)
            {
                var lambda = StripQuotes(call.Arguments[1]) as LambdaExpression;
                if (lambda?.Body is MemberInitExpression init && init.Type == typeof(T))
                {
                    return init.Bindings.Select(b => b.Member.Name).ToHashSet(StringComparer.Ordinal);
                }
                // Anonymous projection: Select(x => new { x.A, B = ... })
                if (lambda?.Body is NewExpression created && created.Type == typeof(T) && created.Members is not null)
                {
                    return created.Members.Select(m => m.Name).ToHashSet(StringComparer.Ordinal);
                }
                return null;
            }
            // Walk past Where/OrderBy/etc. applied after the projection
            if (call.Arguments.Count == 0) break;
            current = call.Arguments[0];
        }
        return null;
    }

    private static Expression StripQuotes(Expression e)
    {
        while (e.NodeType == ExpressionType.Quote) e = ((UnaryExpression)e).Operand;
        return e;
    }
}
