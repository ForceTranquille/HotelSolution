using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.Billing.Payments
{
    public class UpdatePaymentDto
    {
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
    }

}
