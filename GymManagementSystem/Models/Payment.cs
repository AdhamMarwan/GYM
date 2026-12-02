using System;

namespace GymManagementSystem.Models
{
    public class Payment
    {
        public static readonly string[] Methods = { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "Mobile Wallet" };
        public static readonly string[] Statuses = { "Paid", "Pending", "Failed" };

        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Today;
        public string Method { get; set; } = "Cash";
        public string Status { get; set; } = "Paid";
    }
}
