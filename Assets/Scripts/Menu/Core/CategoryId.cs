using System;

namespace Menu.Core
{
    public readonly struct CategoryId : IEquatable<CategoryId>
    {
        public string Value { get; }

        public CategoryId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("CategoryId cannot be empty", nameof(value));

            Value = value;
        }

        public bool Equals(CategoryId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is CategoryId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value;

        public static bool operator ==(CategoryId left, CategoryId right) => left.Equals(right);
        public static bool operator !=(CategoryId left, CategoryId right) => !left.Equals(right);
    }
}
