# Lab 16 Reflection

## 1.
Lab ID: 35  
MAX_YEAR = 4 (35 mod 4 = 3 → +1 = 4)  
MIN_GPA = 3.5 (35 mod 3 = 2 → 2.5 + 1 = 3.5)  
INTAKE_CODE = itiC (35 mod 3 = 2 → C)

## 2.
When a request is made to /students/top/5, the middleware logs [START].
The routing system attempts to match the route but fails due to the constraint.
No controller action is executed and no EF query runs.
Finally, the middleware logs [END] and a 404 response is returned.

## 3.
Both constraints (custom and built-in) are used in route matching.
The difference is that the built-in constraint is provided by ASP.NET,
while the custom constraint is implemented manually using IRouteConstraint.

## 4.
It is a guarantee because attribute routing overrides conventional routing,
so /Students/About will not match unless explicitly defined.