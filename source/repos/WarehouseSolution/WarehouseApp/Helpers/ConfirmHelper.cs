using System.Windows;

namespace WarehouseApp.Helpers;

internal static class ConfirmHelper
{
    public static bool ConfirmDelete(string itemName)
    {
        return MessageBox.Show(
            $"Удалить «{itemName}»?",
            "Подтверждение",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}
