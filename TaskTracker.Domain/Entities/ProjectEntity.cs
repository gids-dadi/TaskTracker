using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Common;

namespace TaskTracker.Domain.Entities
{
    public class ProjectEntity : BaseAuditableEntity
    {
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public Guid OwnerId { get; private set; }
        public bool IsArchived { get; private set; }

        // Navigation properties
        public UserEntity Owner { get; private set; } = default!;
        //public ICollection<ProjectMember> Members { get; private set; } = new List<ProjectMember>();
        //public ICollection<Task> Tasks { get; private set; } = new List<Task>();

        private ProjectEntity() { }

        private ProjectEntity(string name, string? description, Guid ownerId, Guid createdById)
        {
            Name = name;
            Description = description;
            OwnerId = ownerId;
            IsArchived = false;
            SetCreatedBy(createdById);
        }

        public static ProjectEntity Create(
            string name,
            string? description,
            Guid ownerId,
            Guid createdById)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Project name is required", nameof(name));

            if (name.Length > 200)
                throw new ArgumentException("Project name cannot exceed 200 characters", nameof(name));

            return new ProjectEntity(name, description, ownerId, createdById);
        }

        public void UpdateDetails(string name, string? description, Guid updatedById)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Project name is required", nameof(name));

            Name = name;
            Description = description;
            SetUpdatedBy(updatedById);
        }

        public void Archive(Guid archivedById)
        {
            if (IsArchived)
                throw new InvalidOperationException("Project is already archived");

            IsArchived = true;
            SetUpdatedBy(archivedById);
        }

        public void Restore(Guid restoredById)
        {
            if (!IsArchived)
                throw new InvalidOperationException("Project is not archived");

            IsArchived = false;
            SetUpdatedBy(restoredById);
        }

        public void ChangeOwner(Guid newOwnerId, Guid changedById)
        {
            if (newOwnerId == Guid.Empty)
                throw new ArgumentException("New owner ID is required", nameof(newOwnerId));

            OwnerId = newOwnerId;
            SetUpdatedBy(changedById);
        }
    }
}
