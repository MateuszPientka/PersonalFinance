using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalFinance.Models;

public sealed class IncomeTransaction : Transaction
{
    public IncomeTransaction() : base(TransactionType.Income) { }
    public override decimal GetBalanceImpact() => AmountPLN;
}
