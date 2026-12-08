using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalFinance.Models;

public abstract class Transaction
{
    public string? GetCategoryName()
    {
        return Category?.Name;
    }

    public string? GetCategoryIcon()
    {
        return Category?.Icon;
    }
    protected Transaction(TransactionType type)
    {
        Type = type;
    }

    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal AmountPLN { get; set; }

    [Required]
    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "PLN";

    [Required]
    public DateTime Date { get; set; }

    [MaxLength(200)]
    public string? Description { get; set; }

    [Required]
    public TransactionType Type { get; private set; }

    [Required]
    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public abstract decimal GetBalanceImpact();



    public static Transaction Create(TransactionType type) => type switch
    {
        TransactionType.Income => new IncomeTransaction(),
        TransactionType.Expense => new ExpenseTransaction(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}

public enum TransactionType
{
    Income = 0,
    Expense = 1
}