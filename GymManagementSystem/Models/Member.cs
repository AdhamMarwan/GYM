using System;

namespace GymManagementSystem.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public int Age { get; set; } = 25;
        public string Gender { get; set; } = "Male";
        public string MembershipType { get; set; } = "";
        public DateTime JoinDate { get; set; } = DateTime.Today;
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddMonths(1);

        /// <summary>A membership is active until (and including) its expiry date.</summary>
        public bool IsActive
        {
            get { return ExpiryDate.Date >= DateTime.Today; }
        }

        public string Status
        {
            get { return IsActive ? "Active" : "Expired"; }
        }

        public Member Clone()
        {
            return (Member)MemberwiseClone();
        }
    }
}
