using System;
using System.Collections.Generic;
using System.Text;

namespace BlockManager.Core.Domains
{
    public abstract class DomainBase
    {
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
