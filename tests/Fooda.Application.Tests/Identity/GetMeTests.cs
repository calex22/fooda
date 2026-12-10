using Fooda.Application.Identity;
using Fooda.Domain.Household;
using Fooda.Domain.SharedKernel;

namespace Fooda.Application.Tests.Identity;

public class GetMeTests
{
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();

    [Fact]
    public void Returns_the_current_user()
    {
        var user = new CurrentUser(new UserId(Guid.CreateVersion7()), new HouseholdId(Guid.CreateVersion7()));
        _currentUser.Get().Returns(user);

        var result = new GetMe(_currentUser).Handle();

        result.Value.ShouldBe(user);
    }

    [Fact]
    public void Passes_through_the_error_when_there_is_no_household()
    {
        _currentUser.Get().Returns(Error.Forbidden("auth.no_household", "No household."));

        var result = new GetMe(_currentUser).Handle();

        result.Value.ShouldBeOfType<Error>().Value.ShouldBeOfType<ForbiddenError>().Code.ShouldBe("auth.no_household");
    }
}