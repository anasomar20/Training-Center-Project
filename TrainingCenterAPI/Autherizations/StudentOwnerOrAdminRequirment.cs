using Microsoft.AspNetCore.Authorization;

namespace TrainingCenterAPI.Autherizations
{
    public class StudentOwnerOrAdminRequirement : IAuthorizationRequirement
    {
    }
}
