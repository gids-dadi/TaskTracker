using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Common
{
    public class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set; }
        public bool IsDeleted { get; protected set; } = false;
        public void MarkUpdated() => UpdatedAt = DateTime.UtcNow;
        public void SoftDelete() => IsDeleted = true;
    }
}
