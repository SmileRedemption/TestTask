using System;

namespace Menu.Core
{
    public readonly struct LevelId : IEquatable<LevelId>
    {
        private const char Separator = ':';

        public string Value { get; }

        public LevelId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("LevelId cannot be empty", nameof(value));

            Value = value;
        }

        public static LevelId Create(CategoryId categoryId, int levelNumber) =>
            new($"{categoryId.Value}{Separator}{levelNumber}");

        public bool Equals(LevelId other) => Value == other.Value;
        public override bool Equals(object obj) => obj is LevelId other && Equals(other);
        public override int GetHashCode() => Value.GetHashCode();
        public override string ToString() => Value;

        public static bool operator ==(LevelId left, LevelId right) => left.Equals(right);
        public static bool operator !=(LevelId left, LevelId right) => !left.Equals(right);
    }
}
