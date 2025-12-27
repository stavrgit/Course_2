using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Course_2.Login
{
    public class RoleAccess
    {
        public static void Apply(string role, MenuStrip menu)
        {
            foreach (ToolStripMenuItem item in menu.Items)
                item.Visible = false;

            switch (role)
            {
                case "vadim":
                    Show(menu, "заказыToolStripMenuItem", "справкаToolStripMenuItemб", "разноеToolStripMenuItem");
                    break;

                case "denis":
                    Show(menu,
                        "справочникиToolStripMenuItem",
                        "персоналToolStripMenuItem",
                        "заказыToolStripMenuItem",
                        "организацииToolStripMenuItem",
                        "документыToolStripMenuItem",
                        "справкаToolStripMenuItem",
                        "разноеToolStripMenuItem",
                        "аналитикаToolStripMenuItem");
                    break;

                case "anton":
                    Show(menu, "заказыToolStripMenuItem",
                        "справкаToolStripMenuItem",
                        "разноеToolStripMenuItem");
                    break;

                case "dasha":
                    Show(menu, "организацииToolStripMenuItem",
                        "справкаToolStripMenuItem",
                        "разноеToolStripMenuItem");
                    break;

                case "admin1":
                    Show(menu,
                        "справочникиToolStripMenuItem",
                        "персоналToolStripMenuItem",
                        "заказыToolStripMenuItem",
                        "организацииToolStripMenuItem",
                        "документыToolStripMenuItem",
                        "справкаToolStripMenuItem",
                        "разноеToolStripMenuItem",
                        "аналитикаToolStripMenuItem");
                    break;
            }
        }

        private static void Show(MenuStrip menu, params string[] itemNames)
        {
            foreach (ToolStripMenuItem item in menu.Items)
            {
                if (itemNames.Contains(item.Name))
                    item.Visible = true;
            }
        }
    }
}
