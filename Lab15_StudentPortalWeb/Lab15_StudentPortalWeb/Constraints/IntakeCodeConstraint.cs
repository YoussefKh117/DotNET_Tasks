using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System;

namespace Lab15_StudentPortalWeb.Constraints
{
    public class IntakeCodeConstraint : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route,
            string routeKey, RouteValueDictionary values,
            RouteDirection routeDirection)
        {
            if (!values.TryGetValue(routeKey, out var value) || value == null)
                return false;

            return string.Equals(value.ToString(), "itiC", StringComparison.OrdinalIgnoreCase);
        }
    }
}