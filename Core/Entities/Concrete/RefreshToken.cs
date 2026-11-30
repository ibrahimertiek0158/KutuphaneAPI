using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities.Concrete
{
    public class RefreshToken : IEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Token { get; set; }
        public DateTime ExpireDate { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public bool ReplacedByToken { get; set; }

    }
}
