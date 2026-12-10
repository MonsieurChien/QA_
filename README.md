# API tests

Practice project for testing the JSONPlaceholder API with C#, .NET 8 and NUnit. Developed with AI assistance.

## Tests

See [PostTests.cs](Tests/PostTests.cs):

- Get an existing post (3 sets of test data).
- Get a post that does not exist (404).
- Create a post (201 and response data).

JSONPlaceholder simulates creating posts without saving them.

## Run

Install .NET 8 SDK and run from the project folder:

```bash
dotnet test Tests/ApiTests.csproj
```

Internet access is required. No API key is needed.

[Manual test case](docs/manual-test.md)

Tests also run in GitHub Actions. Local execution has not been verified yet.
