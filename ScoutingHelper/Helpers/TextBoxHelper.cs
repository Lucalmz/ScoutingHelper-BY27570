using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace ScoutingHelper.Helpers
{
    public static class TextBoxHelper
    {
        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.RegisterAttached(
                "Placeholder",
                typeof(string),
                typeof(TextBoxHelper),
                new FrameworkPropertyMetadata(null, OnPlaceholderChanged));

        public static string? GetPlaceholder(DependencyObject obj)
            => (string?)obj.GetValue(PlaceholderProperty);

        public static void SetPlaceholder(DependencyObject obj, string? value)
            => obj.SetValue(PlaceholderProperty, value);

        private static void OnPlaceholderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                textBox.Loaded += (s, ev) => ShowOrHidePlaceholder(textBox);
                textBox.TextChanged += (s, ev) => ShowOrHidePlaceholder(textBox);
            }
        }

        private static void ShowOrHidePlaceholder(TextBox textBox)
        {
            var adornerLayer = AdornerLayer.GetAdornerLayer(textBox);
            if (adornerLayer == null) return;

            // Remove existing placeholder adorners
            var adorners = adornerLayer.GetAdorners(textBox);
            if (adorners != null)
            {
                foreach (var ad in adorners.OfType<PlaceholderAdorner>())
                    adornerLayer.Remove(ad);
            }

            if (string.IsNullOrEmpty(textBox.Text))
            {
                var placeholder = GetPlaceholder(textBox);
                var adorner = new PlaceholderAdorner(textBox, placeholder ?? "");
                adornerLayer.Add(adorner);
            }
        }

        private class PlaceholderAdorner : Adorner
        {
            private readonly ContentPresenter _contentPresenter;

            public PlaceholderAdorner(UIElement adornedElement, string placeholder)
                : base(adornedElement)
            {
                IsHitTestVisible = false;
                _contentPresenter = new ContentPresenter
                {
                    Content = placeholder,
                    Opacity = 0.5,
                    Margin = new Thickness(4, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                };
            }

            protected override Visual GetVisualChild(int index) => _contentPresenter;
            protected override int VisualChildrenCount => 1;

            protected override Size MeasureOverride(Size constraint)
            {
                _contentPresenter.Measure(constraint);
                return constraint;
            }

            protected override Size ArrangeOverride(Size finalSize)
            {
                _contentPresenter.Arrange(new Rect(finalSize));
                return finalSize;
            }
        }
    }
}
