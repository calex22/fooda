using Fooda.Domain.Household;

namespace Fooda.Application.Identity;

public sealed record CurrentUser(UserId UserId, HouseholdId HouseholdId);