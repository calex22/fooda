using Fooda.Domain.SharedKernel;

namespace Fooda.Application.Identity;

/// <summary>Query: the calling user and their household.</summary>
public sealed class GetMe(ICurrentUser currentUser)
{
    public Result<CurrentUser> Handle() => currentUser.Get();
}