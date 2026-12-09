using System.Linq.Expressions;

namespace Opcenter.Sdk;

/// <summary>
/// Builds a reusable predicate expression for an OData query.
/// </summary>
/// <typeparam name="TEntity">
/// The entity tested by each condition.
/// </typeparam>
public sealed class ODataPredicateBuilder<TEntity>
{
    private Expression<Func<TEntity, bool>>? _predicate;

    /// <summary>
    /// Adds a predicate using logical AND.
    /// </summary>
    /// <param name="predicate">
    /// The condition to combine with the current predicate.
    /// </param>
    public ODataPredicateBuilder<TEntity> And(Expression<Func<TEntity, bool>> predicate)
    {
        return Append(predicate, ExpressionType.AndAlso);
    }

    /// <summary>
    /// Adds a predicate using logical OR.
    /// </summary>
    /// <param name="predicate">
    /// The condition to combine with the current predicate.
    /// </param>
    public ODataPredicateBuilder<TEntity> Or(Expression<Func<TEntity, bool>> predicate)
    {
        return Append(predicate, ExpressionType.OrElse);
    }

    /// <summary>
    /// Adds the predicate using logical AND when the condition is true.
    /// </summary>
    /// <param name="condition">
    /// Whether to add the predicate to the expression.
    /// </param>
    /// <param name="predicate">
    /// The condition to combine with the current predicate.
    /// </param>
    public ODataPredicateBuilder<TEntity> AndIF(bool condition, Expression<Func<TEntity, bool>> predicate)
    {
        return condition ? And(predicate) : this;
    }

    /// <summary>
    /// Adds the predicate using logical OR when the condition is true.
    /// </summary>
    /// <param name="condition">
    /// Whether to add the predicate to the expression.
    /// </param>
    /// <param name="predicate">
    /// The condition to combine with the current predicate.
    /// </param>
    public ODataPredicateBuilder<TEntity> OrIF(bool condition, Expression<Func<TEntity, bool>> predicate)
    {
        return condition ? Or(predicate) : this;
    }

    /// <summary>
    /// Returns the current expression for use with Where. An empty builder matches every entity.
    /// </summary>
    public Expression<Func<TEntity, bool>> ToExpression()
    {
        return _predicate ?? (_ => true);
    }

    private ODataPredicateBuilder<TEntity> Append(Expression<Func<TEntity, bool>> predicate, ExpressionType operation)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        if (_predicate is null)
        {
            _predicate = predicate;
            return this;
        }

        var parameter = _predicate.Parameters[0];
        var right = new ParameterReplacement(predicate.Parameters[0], parameter).Visit(predicate.Body)!;
        var body = Expression.MakeBinary(operation, _predicate.Body, right);
        _predicate = Expression.Lambda<Func<TEntity, bool>>(body, parameter);
        return this;
    }

    private sealed class ParameterReplacement : ExpressionVisitor
    {
        private readonly ParameterExpression _source;
        private readonly ParameterExpression _target;

        internal ParameterReplacement(ParameterExpression source, ParameterExpression target)
        {
            _source = source;
            _target = target;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            return node == _source ? _target : node;
        }
    }
}
