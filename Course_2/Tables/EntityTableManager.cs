using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Course_2.Data;

namespace Course_2.Tables
{
    public class EntityTableManager
    {
        private readonly DbContext _context;

        public EntityTableManager(DbContext context)
        {
            _context = context;
        }

        public TableControl CreateControl(Type entityType)
        {
            var control = new TableControl();
            control.Initialize(_context, entityType);
            control.Dock = DockStyle.Fill;
            return control;
        }
    }
}