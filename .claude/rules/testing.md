# Tests

Every function you add or change gets tests in the same change. Code without tests is not finished.

## Where the test goes

Put the tests in the test file that matches the class, and create that file if it does not exist yet. One test class per production class, named `<ClassName>Tests`.

| Production code | Test file | Kind |
|---|---|---|
| `Repositorys/XxxRepository.cs` | `Tests/Repositories/Unit/XxxRepositoryTests.cs` | Unit: mocked `estyUsersContext` (Moq + MockQueryable `BuildMockDbSet`) |
| | `Tests/Repositories/Integration/XxxRepositoryIntegrationTests.cs` | Integration: in-memory database from `TestDatabase.CreateSeeded()` |
| `Service/XxxService.cs` | `Tests/Services/XxxServiceTests.cs` | Unit: mocked repository |
| `MyWebApi/Controllers/XxxController.cs` | `Tests/Controllers/XxxControllerTests.cs` | Unit: mocked services, real mapper from `TestMapper.Create()` |
| `Service/Mapping.cs` (a new map) | `Tests/Mappings/MappingTests.cs` | Unit |

A repository function needs both kinds. Every other layer needs unit tests only.

## What to cover

Each function has at least one test, and its tests together cover the whole function:
- The success case.
- Every branch and every failure: not found / `null`, invalid input, the `BadRequest`, `NotFound` and `Unauthorized` paths.
- Each filter or parameter that changes the result (for example each product filter, paging, and an empty list).
- Side effects: a write is verified to be saved (`Verify(... SaveChangesAsync ...)` in unit tests, and read back with a new context in integration tests); a rejected request is verified **not** to call the service (`Times.Never`).
- For a controller: the returned result type and status code, the DTO in the body, and the route values of `CreatedAtAction`.

## How to write them

- Use xUnit `[Fact]`, and `[Theory]` with `[InlineData]` for the same check on several inputs. Use plain `Assert`.
- Name tests `Method_Scenario_ExpectedResult`, for example `Login_WrongPassword_ReturnsNull`.
- Each test has three blocks separated by a blank line: arrange, act, assert. Test one behaviour per test.
- Take sample data from `Tests/TestData/TestEntities.cs` and its constants (`SaraId`, `UnknownId`, ...). Add new sample data there instead of building it inside many tests.
- Shared setup (mocks, the class under test) goes in fields and the constructor. Integration test classes create the context in the constructor and dispose it in `Dispose()`.
- Every integration test uses its own database (`TestDatabase.CreateSeeded()` or `CreateEmpty()`). Never connect to the real `estyUsers` database.
- No `Thread.Sleep`, no randomness and no dependence on test order.
- The clean code rules apply to tests too: no magic numbers, no `!`, no new compiler warnings.

## Before finishing

Run `dotnet test Tests/Tests.csproj`. All tests must pass. Report how many tests were added and which cases they cover.
