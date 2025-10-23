using System;
using OSLite.Domain.ValueObjects;
using Xunit;

namespace OSLite.Domain.Tests
{
    public class MoneyTests
    {
        [Fact]
        public void Money_nao_aceita_negativo()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Money(-1m));
        }

        [Fact]
        public void Money_multiplica_correto()
        {
            var m = new Money(10m);
            var result = m * 3;
            Assert.Equal(30m, result.Value);
        }

        [Fact]
        public void Money_zero_ok()
        {
            var z = Money.Zero;
            Assert.Equal(0m, z.Value);
        }
    }
}
