using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyWeddingManager.Application.Common.DTOS
{
    public class GuestDTO
    {
        public string Firstname { get; private set; } = string.Empty;
        public string? Lastname { get; private set; }
        public string Status { get; private set; }
    }
}