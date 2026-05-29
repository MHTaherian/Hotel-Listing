<details>
  <summary><span style="font-size: 1.75em; font-weight: bold;">HTTP Status Codes</span></summary>

### 1xx – Informational
- **100 Continue**  
  The server acknowledges the request headers; the client can continue sending the body.

- **101 Switching Protocols**  
  The server agrees to switch protocols (e.g., HTTP → WebSocket).

---

### 2xx – Success
- **200 OK**  
  Request succeeded normally. Most common success response.

- **201 Created**  
  A new resource was successfully created (used in POST requests).

- **204 No Content**  
  Request succeeded, but there is no response body (common for DELETE).

---

### 3xx – Redirection
- **301 Moved Permanently**  
  The resource has a new permanent URL.

- **302 Found**  
  Temporary redirect — resource is elsewhere *for now*.

- **304 Not Modified**  
  Tells client to use its cached version (saves bandwidth).

---

### 4xx – Client Errors
- **400 Bad Request**  
  The server cannot process the request due to invalid input.

- **401 Unauthorized**  
  Authentication required but missing or invalid.

- **403 Forbidden**  
  Authenticated, but not allowed to access the resource.

- **404 Not Found**  
  The resource doesn’t exist or the URL is wrong.

- **409 Conflict**  
  The request conflicts with the server’s current state (e.g., duplicate username).

- **422 Unprocessable Entity**  
  The request is syntactically correct but semantically invalid (common in validation errors).

---

### 5xx – Server Errors
- **500 Internal Server Error**  
  Server failed unexpectedly.

- **502 Bad Gateway**  
  Upstream server sent an invalid response (often with reverse proxies).

- **503 Service Unavailable**  
  The server is temporarily down (maintenance, overload).

- **504 Gateway Timeout**  
  Upstream server didn’t respond in time.

</details>

---

## EF Core

<details>
<summary><span style="font-size: 1.5em; font-weight: bold;">EF Core Migrations Workflow</span></summary>

### 1. Install the Entity Framework Core CLI
To manage migrations, you need the `dotnet-ef` global tool. Run this once:
```bash
dotnet tool install --global dotnet-ef
```

---

### 2. Verify Installation
To check if the tool is installed and see which version is running:

```bash
dotnet ef --version
```
If it returns a version number, you are ready to go.

---

### 3. Add a New Migration
Run this from the directory containing your `.csproj` file. Replace InitialCreate with a descriptive name for your changes:

```bash
dotnet ef migrations add InitialCreate
```

---

### 4. Update the Database
To apply the pending migrations to your database:

```bash
dotnet ef database update
```

</details>

---

<details>
<summary><span style="font-size: 1.5em; font-weight: bold;">EF Core Scaffolding (Database-First)</span></summary>

To generate your `DbContext` and entity classes from an existing database, run the following command in `.csproj` folder.

```bash
dotnet ef dbcontext scaffold "YourConnectionString" --context-dir Data -o Models Microsoft.EntityFrameworkCore.SqlServer
```
> **💡 Notes:**
> - You must have the appropriate database provider NuGet package installed (e.g., `Microsoft.EntityFrameworkCore.SqlServer` or `Npgsql.EntityFrameworkCore.PostgreSQL`).
> - **`-o` (or `--output-dir`)**: An extra option you can add to specify where your entity classes are made (your data models) will be generated.
> - **`--context-dir`**: An extra option you can add to specify a *different* folder specifically for your `DbContext` file. (This is highly recommended for keeping your project tidy by separating the database configuration from your model definitions.)
> - **Caution**: If you re-run the command, it may overwrite your files. Use `-f` (force) if you *intend* to overwrite them, but always back up your work if you have manually modified the generated classes.

</details>

---

<details>
<summary><span style="font-size: 1.5em; font-weight: bold;">Scaffolding Database Driven API Endpoints</span></summary>

### What it is
**Scaffolding** is a code generation technique that automatically generates boilerplate code for common application layers.

Here for our EF Core entity, we use scaffolding to generate an API Controller for CRUD endpoints for that entity.

### How to Scaffold an EF Core entity in Rider
1. Right-click any project or folder where you want to generate code.
2. Select **Add** → **Scaffolded Item...**
3. A dialog appears allowing you to choose the type of item:
  - **API Controller with actions, using Entity Framework** (for CRUD endpoints).

### Why use this over the direct menu?
> - **Unified Workflow**: It puts all scaffolding templates in one place, which is helpful if you aren't sure which specific sub-menu has the template you need.
> - **Flexibility**: It often provides more configuration options for the template than the direct "Add Controller" shortcut.
> - **Dependencies**: If required packages are missing, Rider will often prompt you to install them during this flow.

</details>







