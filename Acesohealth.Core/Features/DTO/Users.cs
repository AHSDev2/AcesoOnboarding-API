namespace Acesohealth.Core.Features.DTO
{
    public class Users
    {
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int? UserType { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsVerified { get; set; }
        public bool? IsPasswordReset { get; set; }
        public bool? IsSubscribed { get; set; }
        public DateTime? SubscribedFrom { get; set; }
        public DateTime? SubscribedTo { get; set; }

    }

    public class Usertype
    {
        public int Id { get; set; }
        public string? UserType { get; set; }
    }
}
