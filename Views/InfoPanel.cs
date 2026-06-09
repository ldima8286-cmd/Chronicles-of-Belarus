using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BelarusChronicles.Views
{
    public class InfoPanel : Border
    {
        public InfoPanel(string message)
        {
            Background = new SolidColorBrush(Colors.LightYellow);
            CornerRadius = new CornerRadius(10);
            Padding = new Thickness(20);
            Margin = new Thickness(20);

            var textBlock = new TextBlock
            {
                Text = message,
                FontSize = 16,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new SolidColorBrush(Colors.DarkRed),
                TextAlignment = TextAlignment.Center,
                FontWeight = FontWeights.Bold
            };

            Child = textBlock;
        }
    }
}