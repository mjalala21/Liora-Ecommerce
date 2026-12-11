using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Domain.Enums
{
    public enum PaymentStatus
    {
        Pending = 1,
        Successful = 2,
        Failed = 3,
        Refunded = 4,
        Cancelled = 5
    }
}
