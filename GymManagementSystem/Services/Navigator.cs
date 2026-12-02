using System.Windows.Forms;
using GymManagementSystem.Forms;

namespace GymManagementSystem.Services
{
    public enum AppPage
    {
        Login,
        Dashboard,
        Members,
        Plans,
        Payments
    }

    /// <summary>
    /// Switches between the five application forms. The ApplicationContext keeps the
    /// program alive while one form is replaced by another.
    /// </summary>
    public static class Navigator
    {
        public static readonly ApplicationContext Context = new ApplicationContext();

        public static void Start()
        {
            Context.MainForm = new LoginForm();
        }

        public static void Go(AppPage page)
        {
            Form old = Context.MainForm;
            Form next = Create(page);

            // Keep the window where the user left it (and maximised if it was maximised)
            // when moving between the main application pages.
            if (old is ShellForm && next is ShellForm)
            {
                next.StartPosition = FormStartPosition.Manual;
                if (old.WindowState == FormWindowState.Maximized)
                {
                    next.Location = old.RestoreBounds.Location;
                    next.WindowState = FormWindowState.Maximized;
                }
                else
                {
                    next.Location = old.Location;
                }
            }

            Context.MainForm = next;
            next.Show();
            if (old != null) old.Close();
        }

        private static Form Create(AppPage page)
        {
            switch (page)
            {
                case AppPage.Dashboard: return new DashboardForm();
                case AppPage.Members: return new MembersForm();
                case AppPage.Plans: return new MembershipPlansForm();
                case AppPage.Payments: return new PaymentsForm();
                default: return new LoginForm();
            }
        }
    }
}
