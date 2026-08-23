using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TrainingCenterAPI.Autherizations
{
    public class StudentOwnerOrAdminHandler
        : AuthorizationHandler<StudentOwnerOrAdminRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            StudentOwnerOrAdminRequirement requirement,
            int studentId)
        {
            // Admin override
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            var userType = context.User.FindFirstValue("user_type");
            if (userType != "Student")
                return Task.CompletedTask;

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int authenticatedStudentId) &&
                authenticatedStudentId == studentId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
