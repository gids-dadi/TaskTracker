using System;
using System.Collections.Generic;
using System.Text;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Domain.Entities
{
    public class UserEntity : BaseEntity
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public UserRole Role { get; private set; }
        public bool IsEmailVerified { get; private set; }
        public string? EmailVerificationToken { get; private set; }
        public DateTime? EmailVerifiedAt { get; private set; }
        public string? ResetToken { get; private set; }
        public DateTime? ResetTokenExpiresAt { get; private set; }

        //public ICollection<Project> OwnedProjects { get; private set; } = new List<Project>();
        //public ICollection<ProjectMember> ProjectMemberships { get; private set; } = new List<ProjectMember>();
        //public ICollection<Task> AssignedTasks { get; private set; } = new List<Task>();
        //public ICollection<Task> CreatedTasks { get; private set; } = new List<Task>();

        private UserEntity() { }

        private UserEntity(string firstName, string lastName, string email, string passwordHash, UserRole role)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            Role = UserRole.Member;
            IsEmailVerified = false;
        }

        public static UserEntity Create(string firstName, string lastName, string email, string passwordHash, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("First name is required.", nameof(firstName));

            if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Last name is required.", nameof(lastName));

            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.", nameof(email));

            if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Password hash is required.", nameof(passwordHash));

            return new UserEntity(firstName, lastName, email, passwordHash, role);
        }

        public void UpdateProfile(string firstName, string lastName)
        {

            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required", nameof(firstName));

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required", nameof(lastName));

            FirstName = firstName;
            LastName = lastName;

            MarkUpdated();
        }

        public void ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException("Password hash is required", nameof(newPasswordHash));

            PasswordHash = newPasswordHash;
            ResetToken = null;
            ResetTokenExpiresAt = null;
            MarkUpdated();
        }

        public void SetEmailVerificationToken(string token)
        {
            EmailVerificationToken = token;
            MarkUpdated();
        }

        public void VerifyEmail()
        {
            IsEmailVerified = true;
            EmailVerifiedAt = DateTime.UtcNow;
            EmailVerificationToken = null;
            MarkUpdated();
        }

        public void SetPasswordResetToken(string token, DateTime expiresAt)
        {
            ResetToken = token;
            ResetTokenExpiresAt = expiresAt;
            MarkUpdated();
        }

        public void PromoteToManager()
        {
            if (Role == UserRole.Admin)
                throw new InvalidOperationException("Admin cannot be changed to Manager");

            Role = UserRole.Manager;
            MarkUpdated();
        }

        public void PromoteToAdmin()
        {
            Role = UserRole.Admin;
            MarkUpdated();
        }

        public void DemoteToMember()
        {
            if (Role == UserRole.Admin)
                throw new InvalidOperationException("Cannot demote Admin");

            Role = UserRole.Member;
            MarkUpdated();
        }

        public string GetFullName() => $"{FirstName} {LastName}";
    }
}



