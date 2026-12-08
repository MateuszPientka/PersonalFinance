using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using PersonalFinance.Data;

namespace PersonalFinance.Models
{
    public class FinancialGoal
    {
        public int Id { get; set; }
        public string Name { get; set; } = "New Goal";
        public decimal TargetAmount { get; set; }

        public async Task SaveAsync(AppDbContext context)
        {
            if (Id == 0)
            {
                context.FinancialGoals.Add(this);
            }
            else
            {
                context.FinancialGoals.Update(this);
            }

            await context.SaveChangesAsync();
        }

        public static async Task<FinancialGoal?> FindAsync(
            AppDbContext context, int id)
        {
            return await context.FinancialGoals.FindAsync(id);
        }

        public async Task DeleteAsync(AppDbContext context)
        {
            context.FinancialGoals.Remove(this);
            await context.SaveChangesAsync();
        }
    }
}
