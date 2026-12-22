# 📦 Functional.ResultType 🚀

[![Build](https://github.com/ricardotondello/Functional.ResultType/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/ricardotondello/Functional.ResultType/actions/workflows/dotnet.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_Functional.ResultType&metric=alert_status)](https://sonarcloud.io/dashboard?id=ricardotondello_Functional.ResultType)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_Functional.ResultType&metric=coverage)](https://sonarcloud.io/component_measures?id=ricardotondello_Functional.ResultType&metric=coverage)
[![NuGet latest version](https://badgen.net/nuget/v/Functional.ResultType/latest)](https://nuget.org/packages/Functional.ResultType)
[![NuGet downloads](https://img.shields.io/nuget/dt/Functional.ResultType)](https://www.nuget.org/packages/Functional.ResultType)

A lightweight Result type for functional programming in C#.

## About

`Result<T>` represents the outcome of an operation: a value, whether the operation succeeded, and the reasons behind it.
It lets you handle success and failure explicitly and chain operations, instead of relying on exceptions for control flow.

## Features

- ✅ Simple API for success and failure cases.
- 🔗 Chainable methods, for both `Result<T>` and `Task<Result<T>>`.
- 🧰 Errors and successes with a message and metadata.
- ⚡️ Lightweight, without runtime dependencies.

## Installation 🚀

```shell
dotnet add package Functional.ResultType
```

## Usage 🛠️

```csharp
using Functional.ResultType;
```

### Create a result

```csharp
public record User(int Id, string Name);
```

```csharp
var user = new User(1, "Ann");

var success = Result<User>.Success(user);
var failure = Result<User>.Fail(user, new[] { Error.Create("The name is already taken") });

// The same, with extension methods
var success2 = user.ToResultSuccess<User>();
var failure2 = user.ToResultFail<User>(new[] { Error.Create("The name is already taken") });
```

A failed result also holds a value, which you can use to report what went wrong:

```csharp
if (!failure.IsSuccess)
{
    foreach (var error in failure.Errors)
    {
        Console.WriteLine($"{failure.Value.Name}: {error.Message}");
    }
}
```

| Method | Creates |
|---|---|
| `ToResultSuccess<T>()` | A successful result |
| `ToResultFail<T>()` | A failed result |
| `From<T>(isSuccess, reasons)` | A result with the given status |
| `FromReasons<T>(reasons)` | A result whose status depends on the reasons: all successes or all errors |
| `FromException<T>(exception)` | A failed result, with the full exception text as the error message |
| `Result<T>.TryParse(obj, out result)` | A successful result if the object is a `T`, otherwise a failed one |

### React to a result

The `When` methods execute an action and return the original result:

```csharp
success
    .WhenSuccess(value => Console.WriteLine($"Saved {value.Name}"))
    .WhenFail(() => Console.WriteLine("Not saved"));

success.WhenMatch(
    () => Console.WriteLine("Saved"),
    () => Console.WriteLine("Not saved"));
```

### Chain operations

The `On` methods continue with the result returned by the function. The function is skipped when the status does not match:

```csharp
var saved = success
    .OnSuccess(value => Validate(value))
    .OnSuccess(value => Save(value))
    .OnFail(value => SaveToRetryQueue(value));
```

### Async

Each of these methods has an `Async` version that also works on a `Task<Result<T>>`, so you await only once:

```csharp
var stored = await GetUserAsync(1)
    .OnSuccessAsync(value => SaveAsync(value))
    .WhenFailAsync(value => Console.WriteLine($"Could not save {value.Name}"));
```

| Success | Failure | Both |
|---|---|---|
| `WhenSuccess`, `WhenSuccessAsync` | `WhenFail`, `WhenFailAsync` | `WhenMatch`, `WhenMatchAsync` |
| `OnSuccess`, `OnSuccessAsync` | `OnFail`, `OnFailAsync` | `OnAny`, `OnAnyAsync` |

> `OnAnyAsync(() => ...)` on a `Task<Result<T>>` does not await that task. Use `OnAnyAsync(result => ...)` when the first operation must finish before the next one starts.

### Collections of results

```csharp
var results = new[] { success, failure };

IEnumerable<User> succeeded = results.CollectSuccess();
IEnumerable<User> failed = results.CollectFails();
```

## Compatibility 🧩

The package targets .NET Standard 2.1, so it works with .NET Core 3.0 and later, including all current .NET versions. It has no runtime dependencies.

The extension methods are written with the C# 14 `extension` block syntax. The compiler still emits regular extension methods, so you can call them from projects that use an older C# version. Only building this repository requires the .NET 10 SDK or later.

## Contributing 👥

Contributions are welcome! If you find a bug or have a feature request, please open an issue on GitHub.
If you would like to contribute code, please fork the repository and submit a pull request.

## License 📄

This project is licensed under the MIT License.
See [LICENSE](https://github.com/ricardotondello/Functional.ResultType/blob/main/LICENSE) for more information.

## Support ☕

<a href="https://www.buymeacoffee.com/ricardotondello" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy Me A Coffee" style="height: 60px !important;width: 217px !important;" ></a>
