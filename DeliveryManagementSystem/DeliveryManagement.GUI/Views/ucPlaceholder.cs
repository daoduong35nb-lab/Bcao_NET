using DeliveryManagement.GUI.Theme;
using DeliveryManagement.GUI.Widgets;

namespace DeliveryManagement.GUI.Views;

/// <summary>Màn hình tạm cho các chức năng sẽ được xây dựng ở các giai đoạn sau.</summary>
public sealed class ucPlaceholder : UserControl
{
    public ucPlaceholder(string title, string message)
    {
        BackColor = FlatTheme.Background;

        var card = new CardPanel { Dock = DockStyle.Fill };
        card.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = FlatTheme.TextMuted,
            Font = FlatTheme.HeadingFont,
            Text = $"{title}\r\n\r\n{message}"
        });

        Controls.Add(card);
    }
}
