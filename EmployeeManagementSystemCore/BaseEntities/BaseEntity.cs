using StockApp.Core2.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core2.BaseEntities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public DateTime? CreateDate { get; set; } = DateTime.Now;

        public DateTime? UpdateDate { get; set; }

        public DateTime? DeleteDate { get; set; }

        public EntityStatus? Status { get; set; } = EntityStatus.Active;

        public void AsActive()
        {
            if (Status==EntityStatus.Inactive)
            {
               Status = EntityStatus.Active;
             
                UpdateDate = DateTime.Now;
            }
            
        }

        public void AsInactive()
        {
            if (Status==EntityStatus.Active)
            {
                Status = EntityStatus.Inactive;
               
                UpdateDate = DateTime.Now;
            }
        }
        

    }
}
