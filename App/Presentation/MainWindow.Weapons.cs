using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace HyruleCompanion;

public partial class MainWindow
{
    sealed record WeaponRow(SavedWeapon Weapon, string Display);
    sealed record BonusOption(WeaponBonus Bonus, string Label)
    {
        public override string ToString() => Label;
    }

    static readonly BonusOption[] BonusOptions =
    [
        new(WeaponBonus.None, "No modifier"),
        new(WeaponBonus.AttackUp, "Attack Up"),
        new(WeaponBonus.AttackUpPlus, "Attack Up+"),
        new(WeaponBonus.DurabilityUp, "Durability Up"),
        new(WeaponBonus.DurabilityUpPlus, "Durability Up+"),
        new(WeaponBonus.CriticalHit, "Critical Hit"),
        new(WeaponBonus.LongThrow, "Long Throw")
    ];

    void SpawnBonusChanged(object sender, SelectionChangedEventArgs e)
    {
        SpawnBonusAmount.IsEnabled = SpawnBonusChoice.SelectedItem is BonusOption option &&
            WeaponModifiers.HasAmount(option.Bonus);
    }

    void OpenWeaponEditor(object sender, RoutedEventArgs e)
    {
        Navigate("cheats");
        WeaponEditor.IsExpanded = true;
        if (inventoryOriginal is not null)
        {
            var matching = SavedWeaponChoice.Items.OfType<WeaponRow>()
                .FirstOrDefault(row => row.Weapon.Actor == selected?.Id);
            if (matching is not null) SavedWeaponChoice.SelectedItem = matching;
        }
        WeaponEditor.BringIntoView();
    }

    void RefreshWeapons()
    {
        if (inventoryOriginal is null || inventorySave is null) return;
        string Name(string id) => catalog.FirstOrDefault(i => i.Id == id)?.Name ?? id;
        var previous = (SavedWeaponChoice.SelectedItem as WeaponRow)?.Weapon.Slot;
        var rows = WeaponModifiers.Read(inventoryOriginal)
            .Select(weapon => new WeaponRow(weapon, $"#{weapon.Slot + 1} {Name(weapon.Actor)}" +
                (weapon.Fuse.Length == 0 ? "" : $" + {Name(weapon.Fuse)}")))
            .ToList();
        WeaponBonusChoice.ItemsSource = BonusOptions;
        SavedWeaponChoice.ItemsSource = rows;
        SavedWeaponChoice.SelectedItem = rows.FirstOrDefault(row => row.Weapon.Slot == previous) ?? rows.FirstOrDefault();
        WeaponStatus.Text = $"{System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(inventorySave))} • {rows.Count} weapons";
        WeaponStatus.ToolTip = inventorySave;
    }

    void SavedWeaponChanged(object sender, SelectionChangedEventArgs e)
    {
        var weapon = (SavedWeaponChoice.SelectedItem as WeaponRow)?.Weapon;
        WeaponBonusChoice.SelectedItem = BonusOptions.FirstOrDefault(option => option.Bonus == weapon?.Bonus);
        WeaponBonusAmount.Text = weapon is not null && WeaponModifiers.HasAmount(weapon.Bonus)
            ? weapon.Amount.ToString(CultureInfo.InvariantCulture) : "";
        WeaponBonusChanged(sender, e);
    }

    void WeaponBonusChanged(object sender, SelectionChangedEventArgs e)
    {
        var option = WeaponBonusChoice.SelectedItem as BonusOption;
        ApplyWeaponBonus.IsEnabled = SavedWeaponChoice.SelectedItem is not null && option is not null;
        WeaponBonusAmount.IsEnabled = option is not null && WeaponModifiers.HasAmount(option.Bonus);
    }

    void ApplyWeaponBonusClick(object sender, RoutedEventArgs e)
    {
        if (SavedWeaponChoice.SelectedItem is not WeaponRow row || WeaponBonusChoice.SelectedItem is not BonusOption option) return;
        int amount = 0;
        if (WeaponModifiers.HasAmount(option.Bonus) &&
            (!int.TryParse(WeaponBonusAmount.Text, NumberStyles.None, CultureInfo.InvariantCulture, out amount) ||
                amount is < 1 or > WeaponModifiers.Maximum))
        {
            ShowNotice("Enter a weapon bonus from 1 to 999.");
            return;
        }
        ApplyInventoryEdit(data => WeaponModifiers.Set(data, row.Weapon, option.Bonus, amount));
    }
}
