# Clean code

Apply these rules to code you write or change. Do not reformat or rename unrelated code along the way; mention it instead.

## All code

- Names say what the thing is, in correctly spelled English: `isEmailTaken`, not `flag`. Existing misspelled names (`Repositorys`, `passServise`, `IpassServise`, `UsreServices.cs`) stay unless a rename is requested.
- One method does one thing. Return early instead of nesting ifs.
- Do not repeat logic that exists: password strength belongs in `IpassServise`, not in a second copy.
- Replace unexplained numbers and strings with a named constant or a configuration value (like `passwordStrong`).
- Comments explain why, not what. Leave no commented-out code, unused usings, unused variables or empty scaffolding comments.
- Keep solutions as simple as the task allows. Add no layers, packages or options that nothing uses.

## Layers

- Controllers only validate input, call a service and map to a DTO. Business logic goes in Service; EF queries go only in Repositorys. A controller never touches `estyUsersContext`.
- Endpoints return DTOs, never entities. A new endpoint gets a DTO record in the DTO project and a mapping in `Service/Mapping.cs`.

## C#

- Types, methods, properties and record parameters are PascalCase; locals and parameters camelCase; private fields `_camelCase` and `readonly`; interfaces start with `I`.
- One public type per file, named like the file. A request/response DTO pair may share a file.
- Await all I/O. No `.Result`, `.Wait()` or `async void`.
- Nullability is honest: a method that may find nothing returns `T?`, and its caller handles null (a controller returns `NotFound()`). Do not silence warnings with `!`. Add no new compiler warnings.
- Dependencies arrive through the constructor as interfaces and are registered in `MyWebApi/Program.cs`. Never `new` a service or repository.
- Use `ILogger`, not `Console.WriteLine`. Never log passwords.
- Do not catch an exception only to hide it.

## JavaScript (`MyWebApi/wwwroot`)

- `const` by default, `let` when reassigned, never `var` or an undeclared variable.
- Functions and variables are camelCase. A function called from an HTML `onclick` must be renamed in the HTML and the JS file together.
- Check `response.ok` or the status before reading the body. Use `throw` for errors only, not to report success.
- Put user data on the page with `textContent`, not `innerHTML`.

## Secrets

- No passwords, tokens or keys in any file tracked by git (including `appsettings*.json` and `nlog.config`). Use User Secrets or environment variables.
