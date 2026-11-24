// Copyright (c) CGI France. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace IoTHub.Portal.Infrastructure.Helpers
{
    internal static class NameOrdering
    {
        public static IOrderedQueryable<T> Apply<T>(IQueryable<T> query, string? ordering) where T : EntityBase
        {
            var ordered = query.OrderBy(string.IsNullOrWhiteSpace(ordering) ? "Name" : ordering);
            var normalizer = new NameOrderNormalizer<T>();
            var expression = normalizer.Visit(ordered.Expression);

            return normalizer.HasNameOrder
                ? ((IOrderedQueryable<T>)ordered.Provider.CreateQuery<T>(expression)).ThenBy(entity => entity.Id)
                : ordered;
        }

        private sealed class NameOrderNormalizer<T> : ExpressionVisitor
        {
            public bool HasNameOrder { get; private set; }

            protected override Expression VisitMethodCall(MethodCallExpression node)
            {
                if (node.Method.DeclaringType != typeof(Queryable) ||
                    (node.Method.Name != nameof(Queryable.OrderBy) && node.Method.Name != nameof(Queryable.OrderByDescending) &&
                     node.Method.Name != nameof(Queryable.ThenBy) && node.Method.Name != nameof(Queryable.ThenByDescending)))
                {
                    return node;
                }

                var source = Visit(node.Arguments[0]);
                var nameVisitor = new NameExpressionNormalizer<T>();
                var key = nameVisitor.Visit(node.Arguments[1]);
                this.HasNameOrder |= nameVisitor.HasNameOrder;
                return node.Update(node.Object, new[] { source, key });
            }
        }

        private sealed class NameExpressionNormalizer<T> : ExpressionVisitor
        {
            public bool HasNameOrder { get; private set; }

            protected override Expression VisitMember(MemberExpression node)
            {
                if (node.Expression is ParameterExpression parameter && parameter.Type == typeof(T) && node.Member.Name == "Name" && node.Type == typeof(string))
                {
                    this.HasNameOrder = true;
                    return Expression.Call(node, nameof(string.ToLower), Type.EmptyTypes);
                }

                return base.VisitMember(node);
            }
        }
    }
}
