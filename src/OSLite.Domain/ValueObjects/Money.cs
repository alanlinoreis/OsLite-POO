using System;

namespace OSLite.Domain.ValueObjects
{
    /// <summary>
    /// Value Object para representar dinheiro (imutável e sem identidade).
    /// </summary>
    public readonly record struct Money
    {
        public decimal Value { get; }

        public Money(decimal value)
        {
            if (value < 0m)
                throw new ArgumentOutOfRangeException(nameof(value), "Money value must be >= 0.");
            Value = value;
        }

        public static Money Zero => new(0m);

        public Money Multiply(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be >= 0.");
            return new Money(Value * quantity);
        }

        public static Money operator *(Money money, int quantity) => money.Multiply(quantity);
        public static Money operator +(Money a, Money b) => new Money(a.Value + b.Value);

        public override string ToString() => Value.ToString("C");
    }
}
