using System;
using System.Collections.Generic;
using System.Linq;

namespace WebBudgetApp.Models
{
    public class BudgetManager
    {
        public decimal MonthlyBudget { get; set; }
        public List<Expense> Expenses { get; set; }

        public BudgetManager(decimal startingBudget)
        {
            MonthlyBudget = startingBudget;
            Expenses = new List<Expense>();
        }

        public void AddExpense(string description, decimal amount, string category)
        {
            Expenses.Add(new Expense(description, amount, category));
        }

        public void DeleteExpense(Guid expenseId)
        {
            var itemToRemove = Expenses.FirstOrDefault(e => e.Id == expenseId);
            if (itemToRemove != null)
            {
                Expenses.Remove(itemToRemove);
            }
        }

        public decimal GetTotalSpent() => Expenses.Sum(e => e.Amount);
        
        public decimal GetRemainingBudget() => MonthlyBudget - GetTotalSpent();

        // NEW FEATURE: Group expenses by category to see where money goes!
        public Dictionary<string, decimal> GetSpendingByCategory()
        {
            return Expenses
                .GroupBy(e => e.Category)
                .ToDictionary(group => group.Key, group => group.Sum(e => e.Amount));
        }

        // NEW FEATURE: Allow the user to change their monthly limit
        public void UpdateMonthlyBudget(decimal newAmount)
        {
            MonthlyBudget = newAmount;
        }
    }
}