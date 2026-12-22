using System.ComponentModel.DataAnnotations;

namespace DAChuyenNganh.Goc.Models;

[AttributeUsage(AttributeTargets.Property)]
public sealed class DoChinhXacThapPhanAttribute(int digits) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
        => value is decimal number && decimal.Round(number, digits) != number
            ? new ValidationResult($"Chỉ cho phép tối đa {digits} chữ số thập phân.") : ValidationResult.Success;
}

public static class TienTe
{
    public const decimal GioiHanSoTien = 9999999999999999.99m;
    public static decimal ThanhTien(decimal quantity, decimal unitPrice)
        => decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
}
