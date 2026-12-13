---
name: write-endpoint
description: Write or fix a REST endpoint in this ASP.NET Core project, through every layer (DTO, repository, service, AutoMapper, controller, DI). Use when adding, changing or reviewing a controller action, route or API resource, e.g. "add an endpoint", "תוסיף נקודת קצה", "תכתוב endpoint", "GET/POST/PUT/DELETE ל...".
---

# Write an endpoint

Before writing, read the files of the resource being changed in each layer (`DTO/`, `Repositorys/`, `Service/`, `MyWebApi/Controllers/`). Reuse what exists and change only what the endpoint needs. If the request leaves a business rule open (who may call it, what counts as a duplicate), ask.

The rules in `.claude/rules/rest-api.md` and `.claude/rules/clean-code.md` apply.

## Route and status codes

A new controller is named with a plural noun (`SuppliersController`) and uses `[Route("api/[controller]")]`, so its route is plural. Existing controllers keep their singular routes (`api/Category`, `api/Product`, `api/Order`): do not rename them unless asked, because `MyWebApi/wwwroot/*.js` hardcodes them. Put no verbs in the path: the HTTP method is the verb.

| Action | Route | Success | Failure |
|---|---|---|---|
| List | `GET api/suppliers` | 200, `[]` when empty | |
| One | `GET api/suppliers/{id:int}` | 200 | 404 |
| Create | `POST api/suppliers` | 201 with `CreatedAtAction` | 400 invalid, 409 duplicate |
| Update | `PUT api/suppliers/{id:int}` | 204 | 400, 404 |
| Delete | `DELETE api/suppliers/{id:int}` | 204 | 404 |

Filters and paging go in the query string (`[FromQuery]`), never in a GET body. Paging uses `position` (1-based) and `skip` (page size), like `GET api/Product`. Use `{id:int}` for integer ids.

## Steps

The examples add get-by-id, create and update to the existing `Category` resource.

### 1. DTO (`DTO/`)

Positional records. Follow the project's naming: `XxxDTOGet` goes out, `XxxDTOCreate` comes in (as in `ProductDTOGet`, `OrderDTOGet`, `OrderDTOCreate`). Never accept or return an entity, and never put a password in a response.

```csharp
public record CategoryDTOCreate([Required, StringLength(50)] string CategoryName);
public record CategoryDTOGet(int Id, string CategoryName);
```

Put `[Required]` on every mandatory field, numbers included. On a non-nullable `int` it does not catch a missing value, which becomes 0, so for ids and quantities combine it with a range: `[Required, Range(1, int.MaxValue)] int Quantity`.

### 2. Repository (`Repositorys/ICategoryRepository.cs` and `CategoryRepository.cs`)

Data access only, async all the way. The context is `estyUsersContext` (namespace `Entities.Models`).

```csharp
public async Task<Category?> GetById(int id)
{
    return await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
}

public async Task<Category> Add(Category category)
{
    await _dbContext.Categories.AddAsync(category);
    await _dbContext.SaveChangesAsync();
    return category;
}

public async Task Update(Category category)
{
    _dbContext.Categories.Update(category);
    await _dbContext.SaveChangesAsync();
}
```

If the response DTO has a field from a related entity, load it: `.Include(p => p.Category)`, or `.Include(o => o.OrderItems).ThenInclude(i => i.Product)`. Without it the field is silently null.

### 3. Service (`Service/ICategoryService.cs` and `CategoryService.cs`)

Business rules go here (duplicate checks, setting `OrderDate`, password strength through `IpassServise`). It takes and returns entities, not DTOs or HTTP results.

```csharp
public async Task<Category?> GetById(int id) => await _repository.GetById(id);
public async Task<Category> Add(Category category) => await _repository.Add(category);
public async Task Update(Category category) => await _repository.Update(category);
```

### 4. Mapping (`Service/Mapping.cs`)

One map per direction used: reading needs Entity → Get DTO, writing needs Create DTO → Entity. Nested DTOs need their own maps. For a flattened constructor parameter use `ForCtorParam`, as the existing `CategoryName` and `ProductName` maps do.

```csharp
CreateMap<Category, CategoryDTOGet>();
CreateMap<CategoryDTOCreate, Category>();
```

### 5. Controller (`MyWebApi/Controllers/`)

Thin: map, call the service, choose the status code. No `estyUsersContext`, no business logic.

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<CategoryDTOGet>> Get(int id)
{
    Category? category = await _categoryService.GetById(id);
    if (category == null)
        return NotFound();
    return _mapper.Map<CategoryDTOGet>(category);
}

[HttpPost]
public async Task<ActionResult<CategoryDTOGet>> Post([FromBody] CategoryDTOCreate request)
{
    Category added = await _categoryService.Add(_mapper.Map<Category>(request));
    return CreatedAtAction(nameof(Get), new { id = added.Id }, _mapper.Map<CategoryDTOGet>(added));
}

[HttpPut("{id:int}")]
public async Task<IActionResult> Put(int id, [FromBody] CategoryDTOCreate request)
{
    Category? category = await _categoryService.GetById(id);
    if (category == null)
        return NotFound();
    _mapper.Map(request, category);
    await _categoryService.Update(category);
    return NoContent();
}
```

- `[ApiController]` already returns 400 for an invalid DTO, so do not check `ModelState`.
- Other errors are ProblemDetails: `Problem(detail: "Category already exists", statusCode: 409)`, not plain strings.
- Return a record, not a tuple: tuple fields serialize as `{}`. For a paged list use a record with `Items` and `TotalCount`, like `ProductsPageDTO`.
- If a POST response shows related data, call `GetById` after adding so that `Include` loads it (as `OrderController.Post` does).

### 6. Registration (`MyWebApi/Program.cs`)

For a new resource, register both the service and the repository next to the existing ones, with `AddTransient` like the rest of the project:

```csharp
builder.Services.AddTransient<ISupplierRepository, SupplierRepository>();
builder.Services.AddTransient<ISupplierService, SupplierService>();
```

### 7. Tests (`Tests/`)

Write the tests for every new or changed function, as `.claude/rules/testing.md` describes: repository unit and integration tests, and unit tests for the service, the mapping and the controller.

## Verify

A missing registration or map compiles and fails only at runtime, so building is not enough.

1. Run `dotnet build MyWebApi.slnx` and `dotnet test Tests/Tests.csproj`.
2. Run the app (`dotnet run --project MyWebApi`, listens on `http://localhost:5175`) and call the endpoint: the success case, an id that does not exist, and an invalid body. Check the response body as well as the status code.
3. POST, PUT and DELETE change the real shared database (`estyUsers` on `SRV2\PUPILS`). Ask before calling them with valid data.
4. Stop the app you started. Report what was tested and what was not.
5. If this fixed an entry under "Existing code that differs" in `.claude/rules/rest-api.md`, remove the entry.
