using System.Buffers.Binary;
using System.IO;
using System.Text;

namespace HyruleCompanion;

internal enum WeaponBonus : uint
{
    None = 0xb6eede09,
    AttackUp = 0xa9384c6c,
    AttackUpPlus = 0xdad10617,
    DurabilityUp = 0xd5cad39b,
    DurabilityUpPlus = 0xb2c943ee,
    CriticalHit = 0xd0efac53,
    LongThrow = 0x9659c804
}

internal sealed record SavedWeapon(int Slot, string Actor, string Fuse, WeaponBonus Bonus, int Amount);

internal static class WeaponModifiers
{
    internal const int Maximum = 999;
    const int Slots = 40;
    const int NameSize = 64;

    static (int Names, int Fuses, int Types, int Values) Locate(byte[] data)
    {
        KeyItemAmounts.ValidateSave(data);
        int names = KeyItemAmounts.FindArray(data, 0x65efd0be, NameSize, Slots);
        int fuses = KeyItemAmounts.FindArray(data, 0x80707cad, NameSize, Slots);
        int types = KeyItemAmounts.FindArray(data, 0xdd846288, 4, Slots);
        int values = KeyItemAmounts.FindArray(data, 0xfda1d214, 4, Slots);
        var ranges = new[] { (names, NameSize), (fuses, NameSize), (types, 4), (values, 4) }.OrderBy(x => x.Item1).ToArray();
        for (int i = 1; i < ranges.Length; i++)
            if (ranges[i - 1].Item1 + Slots * ranges[i - 1].Item2 > ranges[i].Item1 - 4)
                throw new InvalidDataException("The save has overlapping weapon inventory data.");
        return (names, fuses, types, values);
    }

    static string ReadName(byte[] data, int start, int slot)
    {
        var field = data.AsSpan(start + slot * NameSize, NameSize);
        int end = field.IndexOf((byte)0);
        if (end < 0) throw new InvalidDataException("The save has an invalid weapon name.");
        return Encoding.UTF8.GetString(field[..end]);
    }

    internal static IReadOnlyList<SavedWeapon> Read(byte[] data)
    {
        var (names, fuses, types, values) = Locate(data);
        var weapons = new List<SavedWeapon>();
        for (int slot = 0; slot < Slots; slot++)
        {
            string actor = ReadName(data, names, slot);
            if (actor.Length == 0) continue;
            weapons.Add(new(slot, actor, ReadName(data, fuses, slot),
                (WeaponBonus)BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(types + slot * 4, 4)),
                BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(values + slot * 4, 4))));
        }
        return weapons;
    }

    internal static void Set(byte[] data, SavedWeapon weapon, WeaponBonus bonus, int amount)
    {
        if (!Enum.IsDefined(bonus) || (HasAmount(bonus) && amount is < 1 or > Maximum))
            throw new ArgumentOutOfRangeException(nameof(amount));
        var (names, fuses, types, values) = Locate(data);
        int slot = weapon.Slot;
        if (slot is < 0 or >= Slots || ReadName(data, names, slot) != weapon.Actor ||
            ReadName(data, fuses, slot) != weapon.Fuse)
            throw new InvalidDataException("The selected weapon changed. Choose it again.");
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(types + slot * 4, 4), (uint)bonus);
        BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(values + slot * 4, 4), HasAmount(bonus) ? amount : 0);
    }

    internal static bool HasAmount(WeaponBonus bonus) =>
        bonus is WeaponBonus.AttackUp or WeaponBonus.AttackUpPlus or WeaponBonus.DurabilityUp or WeaponBonus.DurabilityUpPlus;
}
