using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TestPicPay.DTOs
{
    public class TransferRequest
    {
        public Guid payeeId { get; set; }
        public decimal Value { get; set; }
    }
}