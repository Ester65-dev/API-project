# REST API

How the API should look from the outside. Follow this rule in new endpoints; change existing ones only when asked (see the last section).

## Routes

- A new resource is a plural noun under `api/`: `api/products/{id}`. The HTTP method is the verb, so the path has none.
- Ids go in the path. Filters, sorting and paging are query parameters: `api/products?minPrice=10&position=2`.
- An action that is not create, read, update or delete may be a verb under its resource: `POST api/users/login`.
- A child resource belongs under its parent: `GET api/users/{id}/orders`.
- Every controller has `[ApiController]`.

## HTTP methods

- `GET` never changes data.
- `POST` creates and returns `201` via `CreatedAtAction(nameof(Get), new { id }, dto)`, which adds the `Location` header.
- `PUT` replaces a resource and `DELETE` removes it; repeating either leaves the same result.

## Status codes

| Code | When |
|---|---|
| 200 | A read succeeded. An empty list is `200` with `[]`, not `404` |
| 201 | Created; `CreatedAtAction` adds the `Location` header |
| 204 | An update or delete succeeded, with no body. Never for a failure |
| 400 | The input is invalid (weak password, `position < 1`) |
| 401 | Login failed. Same answer for an unknown email and a wrong password, so that it does not reveal who is registered |
| 404 | The requested id does not exist. Check the service result for null before mapping |
| 409 | It conflicts with existing data, such as an email already in use |
| 500 | An unexpected error only. Never return it on purpose; log it with `ILogger` |

## Bodies

- Accept and return DTO records from the DTO project, never entities. No response contains a password.
- Return `ActionResult<TDto>` so Swagger shows the response type.
- JSON is camelCase, the ASP.NET Core default. Numbers are strict (`JsonNumberHandling.Strict`): send them as numbers, not strings.
- Return errors as ProblemDetails, for example `Problem(detail: "Email is already in use", statusCode: 409)`, not as plain strings. `[ApiController]` already does this for invalid DTOs.
- Lists that can grow are paged with `position` (1-based page number) and `skip` (page size), and return a page DTO with `Items` and `TotalCount`, like `ProductsPageDTO`.
- Every action that touches the database is `async` and awaits the service.

## Existing code that differs

- Routes come from `[Route("api/[controller]")]`, so they are singular: `api/Product`, `api/Category`, `api/Order`, `api/Pass` (only `api/Users` is plural).
- `POST api/Pass` takes a raw string instead of a DTO, and its name does not describe the action (password strength check).
- Errors are returned as plain strings (`BadRequest("not a strong password")`), not ProblemDetails.
- Sign-up does not check whether the email is already in use, so there is no `409`.
- `PUT api/Users/{id}` returns `200` instead of `204`, and gives `500` for an unknown id instead of `404`.

Change the existing endpoints only when asked, and update the calling code in `MyWebApi/wwwroot` in the same change.
