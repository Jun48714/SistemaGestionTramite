using Microsoft.AspNetCore.Authorization;

namespace SistemaGestionTramites.API.Auth;

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string AreaUser = "AreaUser";
    public const string Applicant = "Applicant";
    public const string AreaUserOrAdmin = "AreaUserOrAdmin";
}

