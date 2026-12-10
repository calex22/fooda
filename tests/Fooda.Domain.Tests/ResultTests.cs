using Fooda.Domain.SharedKernel;

namespace Fooda.Domain.Tests;

public class ResultTests
{
    private static Result<int> Parse(string input) =>
        int.TryParse(input, out var value) ? value : Error.Validation("number.invalid", $"'{input}' is not a number.");

    private static string Describe(Result<int> result) => result switch
    {
        int value => $"ok:{value}",
        Error error => error switch
        {
            ValidationError e => $"validation:{e.Code}",
            NotFoundError e => $"not_found:{e.Code}",
            ConflictError e => $"conflict:{e.Code}",
            UnauthorizedError e => $"unauthorized:{e.Code}",
            ForbiddenError e => $"forbidden:{e.Code}",
        },
    };

    [Fact]
    public void Value_converts_to_success() => Describe(Parse("42")).ShouldBe("ok:42");

    [Fact]
    public void Error_converts_to_failure() => Describe(Parse("x")).ShouldBe("validation:number.invalid");

    [Theory]
    [InlineData("validation")]
    [InlineData("not_found")]
    [InlineData("conflict")]
    [InlineData("unauthorized")]
    [InlineData("forbidden")]
    public void Every_error_case_is_distinguishable(string kind)
    {
        Result<int> result = kind switch
        {
            "validation" => Error.Validation("c", "m"),
            "not_found" => Error.NotFound("c", "m"),
            "conflict" => Error.Conflict("c", "m"),
            "unauthorized" => Error.Unauthorized("c", "m"),
            _ => Error.Forbidden("c", "m"),
        };

        Describe(result).ShouldBe($"{kind}:c");
    }
}