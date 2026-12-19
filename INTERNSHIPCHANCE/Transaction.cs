using System;

namespace INTERNSHIPCHANCE
{
    internal class Transaction
    {
        public int Id { get; private set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string PaymentMethod { get; set; }

        public Transaction(
            int id,
            string type,
            decimal amount,
            string category,
            DateTime date,
            string description,
            string paymentMethod)
        {
            Id = id;
            Type = type;
            Amount = amount;
            Category = category;
            Date = date;
            Description = description;
            PaymentMethod = paymentMethod;
        }
    }
}