using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_2.Tables
{
    public static class CRUD
    {
        public static object CreateEntity(Type entityType, Panel editorPanel)
        {
            var entity = Activator.CreateInstance(entityType);

            foreach (var prop in entityType.GetProperties())
            {
                if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                    continue;

                var control = editorPanel.Controls.Find(prop.Name, true).FirstOrDefault();
                if (control == null) continue;

                var value = EditorValue.ReadValue(prop, control);
                if (value != null)
                    prop.SetValue(entity, value);
            }

            return entity;
        }

        public static void UpdateEntity(object entity, Type entityType, Panel editorPanel)
        {
            foreach (var prop in entityType.GetProperties())
            {
                if (prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                    continue;

                var control = editorPanel.Controls.Find(prop.Name, true).FirstOrDefault();
                if (control == null) continue;

                var value = EditorValue.ReadValue(prop, control);
                if (value != null)
                    prop.SetValue(entity, value);
            }
        }
    }
}
