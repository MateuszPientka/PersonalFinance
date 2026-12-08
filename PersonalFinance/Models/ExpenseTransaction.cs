using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalFinance.Models;

public sealed class ExpenseTransaction : Transaction
{
    public ExpenseTransaction() : base(TransactionType.Expense) { }

    public override decimal GetBalanceImpact() => -AmountPLN;
}
