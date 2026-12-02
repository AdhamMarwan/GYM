using System;
using System.Collections.Generic;
using System.Linq;
using GymManagementSystem.Models;

namespace GymManagementSystem.Services
{
    /// <summary>
    /// The single in-memory "database" of the application. Everything lives in Lists and
    /// is lost when the program closes. Raises <see cref="Changed"/> whenever data changes
    /// so that screens (e.g. the Dashboard) can refresh themselves automatically.
    /// </summary>
    public sealed class DataStore
    {
        public static readonly DataStore Instance = new DataStore();

        public List<Member> Members { get; } = new List<Member>();
        public List<MembershipPlan> Plans { get; } = new List<MembershipPlan>();
        public List<Payment> Payments { get; } = new List<Payment>();

        public event EventHandler Changed;

        private int _nextMemberId = 1001;
        private int _nextPlanId = 1;
        private int _nextPaymentId = 5001;

        private DataStore()
        {
            Seed();
        }

        private void RaiseChanged()
        {
            EventHandler handler = Changed;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        // ------------------------------------------------------------------ statistics
        public int TotalMembers { get { return Members.Count; } }
        public int ActiveMembers { get { return Members.Count(m => m.IsActive); } }
        public int ExpiredMembers { get { return Members.Count(m => !m.IsActive); } }

        public decimal TotalRevenue
        {
            get { return Payments.Where(p => p.Status == "Paid").Sum(p => p.Amount); }
        }

        public decimal PendingAmount
        {
            get { return Payments.Where(p => p.Status == "Pending").Sum(p => p.Amount); }
        }

        public List<Member> RecentMembers(int count)
        {
            return Members.OrderByDescending(m => m.JoinDate).ThenByDescending(m => m.Id).Take(count).ToList();
        }

        // ------------------------------------------------------------------ members
        public Member GetMember(int id)
        {
            return Members.FirstOrDefault(m => m.Id == id);
        }

        public void AddMember(Member member)
        {
            member.Id = _nextMemberId++;
            Members.Add(member);
            RaiseChanged();
        }

        public void UpdateMember(Member updated)
        {
            int index = Members.FindIndex(m => m.Id == updated.Id);
            if (index < 0) return;
            Members[index] = updated;
            foreach (Payment p in Payments.Where(p => p.MemberId == updated.Id))
                p.MemberName = updated.FullName;
            RaiseChanged();
        }

        public void DeleteMember(int id)
        {
            Members.RemoveAll(m => m.Id == id);
            RaiseChanged();
        }

        // ------------------------------------------------------------------ plans
        public MembershipPlan GetPlanByName(string name)
        {
            return Plans.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public int MemberCountForPlan(string planName)
        {
            return Members.Count(m => string.Equals(m.MembershipType, planName, StringComparison.OrdinalIgnoreCase));
        }

        public void AddPlan(MembershipPlan plan)
        {
            plan.Id = _nextPlanId++;
            Plans.Add(plan);
            RaiseChanged();
        }

        public void UpdatePlan(MembershipPlan updated)
        {
            int index = Plans.FindIndex(p => p.Id == updated.Id);
            if (index < 0) return;
            string oldName = Plans[index].Name;
            Plans[index] = updated;

            // Keep members in sync when a plan is renamed.
            if (!string.Equals(oldName, updated.Name, StringComparison.Ordinal))
            {
                foreach (Member m in Members.Where(m => string.Equals(m.MembershipType, oldName, StringComparison.OrdinalIgnoreCase)))
                    m.MembershipType = updated.Name;
            }
            RaiseChanged();
        }

        public void DeletePlan(int id)
        {
            Plans.RemoveAll(p => p.Id == id);
            RaiseChanged();
        }

        // ------------------------------------------------------------------ payments
        public void AddPayment(Payment payment)
        {
            payment.Id = _nextPaymentId++;
            Payments.Add(payment);
            RaiseChanged();
        }

        public void DeletePayment(int id)
        {
            Payments.RemoveAll(p => p.Id == id);
            RaiseChanged();
        }

        // ------------------------------------------------------------------ sample data
        private void Seed()
        {
            Plans.Add(new MembershipPlan { Id = _nextPlanId++, Name = "Basic", DurationMonths = 1, Price = 30m,
                Description = "Access to the gym floor and cardio area during standard opening hours." });
            Plans.Add(new MembershipPlan { Id = _nextPlanId++, Name = "Standard", DurationMonths = 3, Price = 80m,
                Description = "Full gym access, group classes and locker usage. Great for building a routine." });
            Plans.Add(new MembershipPlan { Id = _nextPlanId++, Name = "Premium", DurationMonths = 12, Price = 250m,
                Description = "All-access pass: classes, personal trainer sessions, sauna and a custom nutrition plan." });

            SeedMember("Ahmed Hassan",   "+20 100 123 4567", 28, "Male",   "Standard", 30);
            SeedMember("Sara Mahmoud",   "+20 101 234 5678", 29, "Female", "Premium", 120);
            SeedMember("Omar Khaled",    "+20 102 345 6789", 34, "Male",   "Basic", 75);
            SeedMember("Layla Ibrahim",  "+20 109 456 7890", 25, "Female", "Standard", 20);
            SeedMember("Youssef Adel",   "+20 111 567 8901", 31, "Male",   "Premium", 200);
            SeedMember("Nour El-Din",    "+20 112 678 9012", 22, "Female", "Basic", 10);
            SeedMember("Karim Samir",    "+20 120 789 0123", 40, "Male",   "Standard", 150);
            SeedMember("Mona Fathy",     "+20 122 890 1234", 27, "Female", "Basic", 45);
            SeedMember("Hany Mostafa",   "+20 100 901 2345", 36, "Male",   "Premium", 400);
            SeedMember("Dina Tarek",     "+20 106 012 3456", 24, "Female", "Standard", 5);
            SeedMember("Mahmoud Saeed",  "+20 114 123 7890", 45, "Male",   "Basic", 3);
            SeedMember("Salma Ashraf",   "+20 127 234 8901", 30, "Female", "Premium", 60);

            int k = 0;
            foreach (Member m in Members)
            {
                MembershipPlan plan = GetPlanByName(m.MembershipType);
                string status = "Paid";
                if (m.FullName == "Layla Ibrahim") status = "Pending";
                if (m.FullName == "Nour El-Din") status = "Failed";
                SeedPayment(m, plan.Price, m.JoinDate, Payment.Methods[k % Payment.Methods.Length], status);
                k++;
            }

            // Nour's first attempt failed, so she paid again the next day.
            Member nour = Members.First(x => x.FullName == "Nour El-Din");
            SeedPayment(nour, 30m, nour.JoinDate.AddDays(1), "Cash", "Paid");
        }

        private void SeedMember(string name, string phone, int age, string gender, string planName, int joinedDaysAgo)
        {
            MembershipPlan plan = GetPlanByName(planName);
            DateTime join = DateTime.Today.AddDays(-joinedDaysAgo);
            Members.Add(new Member
            {
                Id = _nextMemberId++,
                FullName = name,
                Phone = phone,
                Age = age,
                Gender = gender,
                MembershipType = planName,
                JoinDate = join,
                ExpiryDate = join.AddMonths(plan.DurationMonths)
            });
        }

        private void SeedPayment(Member m, decimal amount, DateTime date, string method, string status)
        {
            Payments.Add(new Payment
            {
                Id = _nextPaymentId++,
                MemberId = m.Id,
                MemberName = m.FullName,
                Amount = amount,
                PaymentDate = date,
                Method = method,
                Status = status
            });
        }
    }
}
