using Fooda.Domain.SharedKernel;

namespace Fooda.Application.Identity;

/// <summary>Driven port: who is calling, and which household they belong to (ADR-0017).</summary>
public interface ICurrentUser
{
    Result<CurrentUser> Get();
}