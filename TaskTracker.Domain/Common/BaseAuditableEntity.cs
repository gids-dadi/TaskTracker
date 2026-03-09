using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Common
{
    public class BaseAuditableEntity : BaseEntity
    {
        public Guid? CreatedById { get; protected set; }
        public Guid? UpdatedById { get; protected set; }

        public void SetCreatedBy(Guid userId)
        {
            CreatedById = userId;
        }

        public void SetUpdatedBy(Guid userId)
        {
            UpdatedById = userId;
            MarkUpdated();
        }

    }
}
