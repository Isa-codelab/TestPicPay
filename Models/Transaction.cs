using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace TestPicPay.Models
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid PayerId {get;set;}
        public User Payer {get;set;} = null!;
        public Guid PayeeId {get;set;}
        public User Payee {get;set;} = null!;
        public decimal Amount {get;set;}
        public DateTime Date {get;set;}
    }
}