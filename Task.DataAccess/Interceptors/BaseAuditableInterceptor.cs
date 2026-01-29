using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Task.DataAccess.Contexts;

namespace Task.DataAccess.Interceptors
{
    internal class BaseAuditableInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            UpdateAuditableDatas(eventData);

            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            UpdateAuditableDatas(eventData);

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private static void UpdateAuditableDatas(DbContextEventData eventData)
        {
            if (eventData.Context is AppDbContext appDbContext)
            {
                var entities = appDbContext.ChangeTracker.Entries<BaseAuditableInterceptor>().ToList();

                foreach ( var entity in entities )
                {
                    switch (entity.State)
                    {
                        
                    }
                }
            }
        }
    }
}
