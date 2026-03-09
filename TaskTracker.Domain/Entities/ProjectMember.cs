using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Domain.Entities
{
    public class ProjectMember : BaseAuditableEntity
    {
        public Guid ProjectId { get; private set; }
        public Guid UserId { get; private set; }
        public ProjectRole Role { get; private set; }
        public DateTime JoinedAt { get; private set; }

        // Navigation properties
        public ProjectEntity Project { get; private set; } = default!;
        public UserEntity User { get; private set; } = default!;

        // Private constructor
        private ProjectMember() { }

        private ProjectMember(
            Guid projectId,
            Guid userId,
            ProjectRole role,
            Guid addedById)
        {
            ProjectId = projectId;
            UserId = userId;
            Role = role;
            JoinedAt = DateTime.UtcNow;
            SetCreatedBy(addedById);
        }

        // ✅ Factory Method
        public static ProjectMember Create(
            Guid projectId,
            Guid userId,
            ProjectRole role,
            Guid addedById)
        {
            if (projectId == Guid.Empty)
                throw new ArgumentException("Project ID is required", nameof(projectId));

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required", nameof(userId));

            return new ProjectMember(projectId, userId, role, addedById);
        }

        // ✅ Business Methods
        public void PromoteToManager(Guid promotedById)
        {
            if (Role == ProjectRole.Manager)
                throw new InvalidOperationException("User is already a Manager");

            Role = ProjectRole.Manager;
            SetUpdatedBy(promotedById);
        }

        public void DemoteToMember(Guid demotedById)
        {
            if (Role == ProjectRole.Member)
                throw new InvalidOperationException("User is already a Member");

            Role = ProjectRole.Member;
            SetUpdatedBy(demotedById);
        }

        public void UpdateRole(ProjectRole newRole, Guid updatedById)
        {
            if (Role == newRole)
                throw new InvalidOperationException($"User already has {newRole} role");

            Role = newRole;
            SetUpdatedBy(updatedById);
        }
    }
}
}
