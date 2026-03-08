using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyWeddingManager.Application.Common.DTOS
{
    public class WeddingDTO
    {
        public string Title { get; private set; } = string.Empty;
        public DateTime? Date { get; private set; }
    }
}