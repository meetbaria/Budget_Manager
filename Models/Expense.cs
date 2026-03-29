using System;

namespace WebBudgetApp.Models
{
    public class Expense
    {
        public Guid Id { get; set; } 
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; } 
        public DateTime Date { get; set; }

        public Expense(string description, decimal amount, string category)
        {
            Id = Guid.NewGuid(); 
            Description = description;
            Amount = amount;
            Category = category;
            Date = DateTime.Now;
        }
    }
}