using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace HyruleCompanion;

public partial class MainWindow
{
    string? inventorySave;
    byte[]? inventoryOriginal;
    KeyItem SelectedKeyItem => (KeyItem)KeyItemChoice.SelectedIndex;

    void ChooseInventorySave(object sender, RoutedEventArgs e)
    {
        try
        {
            string root = Path.Combine(Path.GetDirectoryName(settings.GamePath)!, "profile", "save");
            var latest = Directory.Exists(root)
                ? Directory.EnumerateFiles(root, "progress.sav", SearchOption.AllDirectories)
                    .OrderByDescending(File.GetLastWriteTime).FirstOrDefault()
                : null;
            var dialog = new OpenFileDialog
            {
                Title = "Choose the TOTK save slot to edit",
                FileName = "progress.sav",
                Filter = "TOTK progress save (progress.sav)|progress.sav",
                InitialDirectory = latest is null ? root : Path.GetDirectoryName(latest)
            };
            if (dialog.ShowDialog(this) != true) return;
            var bytes = File.ReadAllBytes(dialog.FileName);
            KeyItemAmounts.Read(bytes, SelectedKeyItem);
            WeaponModifiers.Read(bytes);
            inventorySave = dialog.FileName;
            inventoryOriginal = bytes;
            RefreshInventoryEditor();
        }
        catch (Exception ex) { ShowNotice(ex.Message); }
    }

    void KeyItemChoiceChanged(object sender, SelectionChangedEventArgs e)
    {
        if (inventoryOriginal is not null) RefreshKeyItemAmount();
    }

    void RefreshKeyItemAmount()
    {
        if (inventoryOriginal is null || inventorySave is null) return;
        int current = KeyItemAmounts.Read(inventoryOriginal, SelectedKeyItem);
        KeyItemAmount.Text = current.ToString(CultureInfo.InvariantCulture);
        KeyItemStatus.Text = $"{Path.GetFileName(Path.GetDirectoryName(inventorySave))} • current amount {current}";
        KeyItemStatus.ToolTip = inventorySave;
        ApplyKeyItemAmount.IsEnabled = true;
    }

    void ApplyKeyItemAmountClick(object sender, RoutedEventArgs e)
    {
        if (inventoryOriginal is null || inventorySave is null) return;
        if (!int.TryParse(KeyItemAmount.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int amount) ||
            amount is < 0 or > KeyItemAmounts.Maximum)
        {
            ShowNotice("Enter a whole number from 0 to 999.");
            return;
        }
        ApplyInventoryEdit(data => KeyItemAmounts.Set(data, SelectedKeyItem, amount));
    }

    void RefreshInventoryEditor()
    {
        RefreshKeyItemAmount();
        RefreshWeapons();
    }

    void ApplyInventoryEdit(Action<byte[]> edit)
    {
        if (inventoryOriginal is null || inventorySave is null) return;
        string? temp = null;
        try
        {
            RequireTotkClosed();
            var latest = File.ReadAllBytes(inventorySave);
            if (!latest.AsSpan().SequenceEqual(inventoryOriginal))
            {
                KeyItemAmounts.Read(latest, SelectedKeyItem);
                WeaponModifiers.Read(latest);
                inventoryOriginal = latest;
                RefreshInventoryEditor();
                ShowNotice("This save changed since you selected it. Review the refreshed amount and try again.");
                return;
            }
            var updated = (byte[])latest.Clone();
            edit(updated);
            if (updated.AsSpan().SequenceEqual(latest)) return;

            var backupFolder = Path.Combine(AppContext.BaseDirectory, "backups", "inventory");
            Directory.CreateDirectory(backupFolder);
            var backup = Path.Combine(backupFolder, $"{Path.GetFileName(Path.GetDirectoryName(inventorySave))}-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.sav");
            File.WriteAllBytes(backup, latest);
            temp = inventorySave + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllBytes(temp, updated);
            RequireTotkClosed();
            if (!File.ReadAllBytes(inventorySave).AsSpan().SequenceEqual(latest))
                throw new IOException("This save changed during editing. Choose the slot again.");
            File.Replace(temp, inventorySave, null);
            inventoryOriginal = updated;
            RefreshInventoryEditor();
            ShowNotice("Saved the inventory amount. Load this slot in TOTK. The original is in backups/inventory.");
        }
        catch (Exception ex) { ShowNotice(ex.Message); }
        finally
        {
            if (temp is not null)
                try { File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    void RequireTotkClosed()
    {
        var gameName = Path.GetFileNameWithoutExtension(settings.GamePath);
        if (IsRunning("totk") || (gameName is not null && IsRunning(gameName)))
            throw new InvalidOperationException("Close TOTK before applying a save edit.");
    }

    static bool IsRunning(string name)
    {
        var processes = Process.GetProcessesByName(name);
        foreach (var process in processes) process.Dispose();
        return processes.Length > 0;
    }
}
