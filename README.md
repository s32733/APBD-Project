# Revenue Recognition System

REST API for managing customers, selling software, creating contracts and calculating revenue.

## Run

```
dotnet test RevenueRecognition.slnx
dotnet run --project RevenueRecognition.Api/RevenueRecognition.Api.csproj
```


Swagger: `http://localhost:5128/swagger`


The app seeds two employees at startup:

```
Username / Password / Role
-------- ---------- ------
admin / admin123 / Admin
user / user123  / User
```

Login endpoint: `POST /api/auth/login`.
Use the returned JWT in Swagger authorization.
