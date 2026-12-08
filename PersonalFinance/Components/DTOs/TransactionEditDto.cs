


using System;
using System.ComponentModel.DataAnnotations;
using PersonalFinance.Models;

namespace PersonalFinance.Components.DTOs;

public class TransactionEditDto
{
    public int Id { get; init; }

    [Range(0.01, double.MaxValue,
        ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "PLN";

    public DateTime Date { get; set; }

    public int CategoryId { get; set; }

    public TransactionType Type { get; init; }
}

