using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Enums;
using TaskStatus = TaskTracker.Domain.Enums.TaskStatus;

namespace TaskTracker.Domain.Entities
{
    public class Task : BaseAuditableEntity
    {
        public string Title { get; private set; }
        public string? Description { get; private set; }
        public Guid ProjectId { get; private set; }
        public Guid? AssignedToUserId { get; private set; }
        public TaskStatus Status { get; private set; }
        public TaskPriority Priority { get; private set; }
        public DateTime? DueDate { get; private set; }
        public decimal? EstimatedHours { get; private set; }
        public decimal? ActualHours { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public string? Tags { get; private set; }

        // Navigation properties
        public ProjectEntity Project { get; private set; } = default!;
        public UserEntity? AssignedToUser { get; private set; }
        public UserEntity CreatedByUser { get; private set; } = default!;

        // Collections (for Phase 3)
        // public ICollection<TaskComment> Comments { get; private set; } = new List<TaskComment>();
        // public ICollection<TaskAttachment> Attachments { get; private set; } = new List<TaskAttachment>();

        // Private constructor
        private Task() { }

        private Task(
            string title,
            string? description,
            Guid projectId,
            Guid createdById,
            TaskPriority priority = TaskPriority.Medium)
        {
            Title = title;
            Description = description;
            ProjectId = projectId;
            Status = TaskStatus.Todo;
            Priority = priority;
            SetCreatedBy(createdById);
        }

        // ✅ Factory Method
        public static Task Create(
            string title,
            string? description,
            Guid projectId,
            Guid createdById,
            TaskPriority priority = TaskPriority.Medium)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title is required", nameof(title));

            if (title.Length > 200)
                throw new ArgumentException("Task title cannot exceed 200 characters", nameof(title));

            if (projectId == Guid.Empty)
                throw new ArgumentException("Project ID is required", nameof(projectId));

            return new Task(title, description, projectId, createdById, priority);
        }

        // ✅ Business Methods

        public void UpdateDetails(
            string title,
            string? description,
            Guid updatedById)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title is required", nameof(title));

            if (title.Length > 200)
                throw new ArgumentException("Task title cannot exceed 200 characters", nameof(title));

            Title = title;
            Description = description;
            SetUpdatedBy(updatedById);
        }

        public void AssignTo(Guid userId, Guid assignedById)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required", nameof(userId));

            AssignedToUserId = userId;
            SetUpdatedBy(assignedById);
        }

        public void Unassign(Guid unassignedById)
        {
            AssignedToUserId = null;
            SetUpdatedBy(unassignedById);
        }

        public void ChangeStatus(TaskStatus newStatus, Guid changedById)
        {
            if (Status == newStatus)
                throw new InvalidOperationException($"Task is already in {newStatus} status");

            // Business rule: Can't reopen completed tasks directly
            if (Status == TaskStatus.Done && newStatus != TaskStatus.Todo)
                throw new InvalidOperationException("Completed tasks can only be reopened to Todo");

            var previousStatus = Status;
            Status = newStatus;

            if (newStatus == TaskStatus.Done)
            {
                CompletedAt = DateTime.UtcNow;
            }
            else if (previousStatus == TaskStatus.Done)
            {
                CompletedAt = null;
            }

            SetUpdatedBy(changedById);
        }

        public void SetPriority(TaskPriority priority, Guid updatedById)
        {
            if (Priority == priority)
                throw new InvalidOperationException($"Task already has {priority} priority");

            Priority = priority;
            SetUpdatedBy(updatedById);
        }

        public void SetDueDate(DateTime? dueDate, Guid updatedById)
        {
            if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow)
                throw new ArgumentException("Due date cannot be in the past", nameof(dueDate));

            DueDate = dueDate;
            SetUpdatedBy(updatedById);
        }

        public void SetEstimatedHours(decimal hours, Guid updatedById)
        {
            if (hours < 0)
                throw new ArgumentException("Estimated hours cannot be negative", nameof(hours));

            if (hours > 1000)
                throw new ArgumentException("Estimated hours cannot exceed 1000", nameof(hours));

            EstimatedHours = hours;
            SetUpdatedBy(updatedById);
        }

        public void LogActualHours(decimal hours, Guid updatedById)
        {
            if (hours < 0)
                throw new ArgumentException("Actual hours cannot be negative", nameof(hours));

            if (hours > 1000)
                throw new ArgumentException("Actual hours cannot exceed 1000", nameof(hours));

            ActualHours = hours;
            SetUpdatedBy(updatedById);
        }

        public void MarkComplete(Guid completedById)
        {
            if (Status == TaskStatus.Done)
                throw new InvalidOperationException("Task is already completed");

            Status = TaskStatus.Done;
            CompletedAt = DateTime.UtcNow;
            SetUpdatedBy(completedById);
        }

        public void Reopen(Guid reopenedById)
        {
            if (Status != TaskStatus.Done)
                throw new InvalidOperationException("Only completed tasks can be reopened");

            Status = TaskStatus.Todo;
            CompletedAt = null;
            SetUpdatedBy(reopenedById);
        }

        public void AddTags(string tags, Guid updatedById)
        {
            if (string.IsNullOrWhiteSpace(tags))
                throw new ArgumentException("Tags cannot be empty", nameof(tags));

            Tags = tags.ToLowerInvariant().Trim();
            SetUpdatedBy(updatedById);
        }

        public void ClearTags(Guid updatedById)
        {
            Tags = null;
            SetUpdatedBy(updatedById);
        }

        public bool IsOverdue() => DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != TaskStatus.Done;

        public bool IsAssigned() => AssignedToUserId.HasValue;

        public bool IsCompleted() => Status == TaskStatus.Done;
    }
}
}
