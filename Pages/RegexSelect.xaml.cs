using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UnrealBatchAssetDumper.Pages
{
    public partial class RegexSelect : UserControl
    {
        public ObservableCollection<string> IncludeItems { get; set; } = new ObservableCollection<string>() {"New Include Item"};
        public ObservableCollection<string> ExcludeItems { get; set; } = new ObservableCollection<string>() {"New Exclude Item"};

        public RegexSelect()
        {
            InitializeComponent();
            DataContext = this;

            IncludeBox.ItemsSource = IncludeItems;
            ExcludeBox.ItemsSource = ExcludeItems;

            IncludeBox.ItemContainerGenerator.StatusChanged += (s, e) =>
            {
                if (IncludeBox.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                    AttachDoubleClickHandlers(IncludeBox, IncludeItems);
            };

            ExcludeBox.ItemContainerGenerator.StatusChanged += (s, e) =>
            {
                if (ExcludeBox.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                    AttachDoubleClickHandlers(ExcludeBox, ExcludeItems);
            };
        }

        private void AttachDoubleClickHandlers(ListBox listBox, ObservableCollection<string> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                var itemContainer = listBox.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
                if (itemContainer != null)
                {
                    itemContainer.PreviewMouseDoubleClick -= ItemContainer_PreviewMouseDoubleClick;
                    itemContainer.PreviewMouseDoubleClick += ItemContainer_PreviewMouseDoubleClick;
                }
            }
        }

        private void ItemContainer_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is not ListBoxItem listBoxItem)
                return;

            // Figure out which ListBox and ObservableCollection this item belongs to
            ListBox? parentListBox = FindParentListBox(listBoxItem);
            if (parentListBox == null) return;

            ObservableCollection<string>? items = null;
            if (parentListBox == IncludeBox) items = IncludeItems;
            else if (parentListBox == ExcludeBox) items = ExcludeItems;
            else return;

            int index = parentListBox.ItemContainerGenerator.IndexFromContainer(listBoxItem);
            if (index < 0 || index >= items.Count) return;

            var textBox = new TextBox
            {
                Text = items[index],
                Margin = new Thickness(2)
            };

            textBox.LostFocus += (s, e2) => FinishEditing(textBox, index, items, parentListBox);
            textBox.KeyDown += (s, e2) =>
            {
                if (e2.Key == Key.Enter)
                {
                    FinishEditing(textBox, index, items, parentListBox);
                    e2.Handled = true;
                }
                else if (e2.Key == Key.Escape)
                {
                    RestoreListBoxItem(index, items, parentListBox);
                    e2.Handled = true;
                }
            };

            listBoxItem.Content = textBox;
            textBox.Focus();
            textBox.SelectAll();
        }

        private static ListBox? FindParentListBox(DependencyObject child)
        {
            DependencyObject? current = child;
            while (current != null)
            {
                if (current is ListBox listBox) return listBox;
                current = System.Windows.Media.VisualTreeHelper.GetParent(current);
            }
            return null;
        }

        private void FinishEditing(TextBox textBox, int index, ObservableCollection<string> items, ListBox listBox)
        {
            var newText = textBox.Text.Trim();
            if (!string.IsNullOrEmpty(newText))
            {
                items[index] = newText;
            }
            RestoreListBoxItem(index, items, listBox);
        }

        private void RestoreListBoxItem(int index, ObservableCollection<string> items, ListBox listBox)
        {
            var itemContainer = listBox.ItemContainerGenerator.ContainerFromIndex(index) as ListBoxItem;
            if (itemContainer != null)
            {
                itemContainer.Content = items[index];
            }
        }

        private void AddInclude_Click(object sender, RoutedEventArgs e)
        {
            IncludeItems.Add("New Include item");
        }

        private void RemoveInclude_Click(object sender, RoutedEventArgs e)
        {
            if (IncludeBox.SelectedIndex >= 0)
                IncludeItems.RemoveAt(IncludeBox.SelectedIndex);
        }

        private void AddExclude_Click(object sender, RoutedEventArgs e)
        {
            ExcludeItems.Add("New Exclude item");
        }

        private void RemoveExclude_Click(object sender, RoutedEventArgs e)
        {
            if (ExcludeBox.SelectedIndex >= 0)
                ExcludeItems.RemoveAt(ExcludeBox.SelectedIndex);
        }
    }
}
