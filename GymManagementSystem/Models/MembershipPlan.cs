namespace GymManagementSystem.Models
{
    public class MembershipPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int DurationMonths { get; set; } = 1;
        public decimal Price { get; set; }
        public string Description { get; set; } = "";

        public string DurationText
        {
            get
            {
                if (DurationMonths % 12 == 0)
                {
                    int years = DurationMonths / 12;
                    return years == 1 ? "1 Year" : years + " Years";
                }
                return DurationMonths == 1 ? "1 Month" : DurationMonths + " Months";
            }
        }

        public MembershipPlan Clone()
        {
            return (MembershipPlan)MemberwiseClone();
        }
    }
}
