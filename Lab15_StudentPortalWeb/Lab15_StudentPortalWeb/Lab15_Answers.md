# Part D

## D2

### Exception Type

System.InvalidOperationException

---

### First sentence of the message

Unable to resolve service for type
'Lab15_StudentPortalWeb.Models.StudentPortalContext'
while attempting to activate
'Lab15_StudentPortalWeb.Controllers.HomeController'.

---

### Which type does it name?

StudentPortalContext

---

### Did the failure happen at startup or when visiting the page?

The application started successfully.

The failure happened only when I visited the Home page because ASP.NET Core tried to create HomeController using Dependency Injection.

---

### Compare with Part B.2

My prediction was correct.

The application compiled and started normally.

The exception occurred only when the controller was requested.


## D5

### What happened?

The application started successfully and served the page normally.

No startup exception occurred after registering the DbContext as Singleton.


## D6

This is bad news, not good news.

The application may appear to work at first, but a Singleton DbContext would eventually be shared across multiple requests and users. Since DbContext is not thread-safe, concurrent requests could cause data corruption, tracking problems, or unexpected exceptions under real application load.



# Part E

## E9

| | Stamp A | Stamp B |
|---|---|---|
| First Load | a9d121af | a9d121af |
| Second Load | a9d121af | a9d121af |

---

## E10

### Q1

Yes.

Stamp A and Stamp B matched within the same page load because my assigned lifetime is **Singleton** (Lab ID = 35 → 35 mod 3 = 2).

A Singleton service creates only one instance for the entire application's lifetime, so both constructor parameters received the same object.

---

### Q2

No.

The stamps did not change between page loads because the service is registered as **Singleton**.

The same service instance is reused for every request while the application is running.

---

### Q3

My Lab ID is **35**, so my assigned lifetime is **Singleton**.

Neighbour Lab ID: __________

Neighbour Lifetime: __________

Observation:

The neighbour observed behavior that matches the lifetime assigned to them.

If they were assigned Scoped, both stamps matched within one request but changed after refreshing the page.

If they were assigned Transient, Stamp A and Stamp B were different even within the same request.


# Part F

## F4

### Console Output

```
[START] /
[END] /

[START] /lib/bootstrap/dist/css/bootstrap.min.css
[END] /lib/bootstrap/dist/css/bootstrap.min.css

[START] /css/site.css
[END] /css/site.css

[START] /lib/bootstrap/dist/js/bootstrap.bundle.min.js
[END] /lib/bootstrap/dist/js/bootstrap.bundle.min.js

[START] /Lab15_StudentPortalWeb.styles.css
[END] /Lab15_StudentPortalWeb.styles.css

[START] /lib/jquery/dist/jquery.min.js
[END] /lib/jquery/dist/jquery.min.js

[START] /js/site.js
[END] /js/site.js
```

---

### How many [START] lines appeared?

7

---

### Request Paths

- /
- /lib/bootstrap/dist/css/bootstrap.min.css
- /css/site.css
- /lib/bootstrap/dist/js/bootstrap.bundle.min.js
- /Lab15_StudentPortalWeb.styles.css
- /lib/jquery/dist/jquery.min.js
- /js/site.js

---

### Why did one page produce multiple requests?

The browser first requests the HTML page, then sends additional requests for every CSS and JavaScript file referenced by that page.


## F5

### Console Output

```
[START] /audit-35
[AUDIT] Youssef Khaled saw a request for /audit-35
[END] /audit-35
```

### Why did the middleware run even though no controller matched the URL?

The middleware runs before ASP.NET Core tries to match the request to a controller.

It executes for every incoming HTTP request, regardless of whether a matching endpoint exists.

The request eventually returned a 404 response because no controller or action handled `/audit-35`.


## F7

### Which paths disappeared?

None.

After moving the middleware after `MapStaticAssets()`, all CSS and JavaScript requests were still logged.

---

### Why?

In this project (using the .NET 10 template with `MapStaticAssets()`), moving the middleware after `MapStaticAssets()` did not prevent the middleware from seeing requests for the static assets.

Therefore, the middleware still logged requests for the HTML page as well as the CSS and JavaScript files.

---

### Comparison with Part B.3

My prediction was **not correct**.

I expected only the HTML request to reach the middleware after moving it, but in my project the middleware still logged all requests.



# Part G

## G1

Deleting `OnConfiguring()` made the DbContext independent of a specific database configuration.

The connection string is now provided through Dependency Injection, making the application easier to configure, test and maintain.

---

## G2

The application failed because the required service was never registered in the Dependency Injection container.

Failing immediately is better because the problem is detected early instead of allowing users to discover it later while using the application.

---

## G3

The middleware position changed which requests it received without generating any compiler errors.

This is similar to Session 13 when forgetting `Include()` caused navigation properties not to load, and Session 14 when using `AsNoTracking()` prevented Entity Framework Core from tracking changes, so `SaveChanges()` had no effect.

---

## G4

The console application owns the migration history for the database.

If both the console application and the web application managed migrations independently, they could generate conflicting migrations and attempt to recreate or modify existing tables, causing migration conflicts and possible database errors.