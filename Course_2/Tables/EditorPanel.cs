using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_2.Tables
{
    public static class EditorPanel
    {
        public static void EditorControls(Panel panel, Type entityType, DbContext ctx, IEnumerable<object> entityList)
        {
            panel.Controls.Clear();
            panel.AutoScroll = true;

            int y = 10;
            foreach (var prop in entityType.GetProperties())
            {
                var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                if (!prop.PropertyType.IsValueType && prop.PropertyType != typeof(string))
                    continue;

                var label = new Label
                {
                    Text = HeaderLocalizer.GetHeader(entityType, prop.Name),
                    Location = new Point(10, y + 3),
                    AutoSize = true
                };
                panel.Controls.Add(label);

                var inputControl = Editor.CreateEditor(prop, entityList, ctx, entityType);
                inputControl.Location = new Point(150, y);

                panel.Controls.Add(inputControl);
                y += 35;
            }
        }
    }

}
