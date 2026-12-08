using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinance.Models
{
    public class FinancialGoal
    {
        public int Id { get; set; }
        public string Name { get; private set; } = "New Goal";
        public decimal TargetAmount { get; private set; } = 1000;

        public void UpdateGoal(string name, decimal targetAmount)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Goal name cannot be empty.");
            }

            if (targetAmount <= 0)
            {
                throw new ArgumentException(
                    "Target amount must be greater than zero.");
            }

            Name = name;
            TargetAmount = targetAmount;
        }
    }
}
