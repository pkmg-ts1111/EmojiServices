using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using EmojiServices.Models;
using EmojiServices.Services;

namespace EmojiServices
{
    public partial class MainWindow : Window
    {
        private readonly ConfigService configService;
        private readonly EmojiDataService emojiDataService;
        private readonly EmojiRenderService emojiRenderService;

        private AppConfig config;
        private Dictionary<string, List<EmojiGroup>> emojiData = new();
        private ObservableCollection<EmojiItem> favorites = new();
        private Dictionary<MenuItem, string> versionMenuItems = new();
        private Dictionary<MenuItem, int> sizeMenuItems = new();

        public MainWindow()
        {
            InitializeComponent();

            configService = new ConfigService();
            emojiDataService = new EmojiDataService();
            emojiRenderService = new EmojiRenderService();

            InitializeMenuItems();
        }

        private void InitializeMenuItems()
        {
            versionMenuItems[menu10_0] = "10.0";
            versionMenuItems[menu11_0] = "11.0";
            versionMenuItems[menu12_0] = "12.0";
            versionMenuItems[menu12_1] = "12.1";
            versionMenuItems[menu13_0] = "13.0";
            versionMenuItems[menu14_0] = "14.0";
            versionMenuItems[menu15_0] = "15.0";
            versionMenuItems[menu15_1] = "15.1";
            versionMenuItems[menu16_0] = "16.0";
            versionMenuItems[menu17_0] = "17.0";

            sizeMenuItems[menuSize96] = 96;
            sizeMenuItems[menuSize128] = 128;
            sizeMenuItems[menuSize192] = 192;
            sizeMenuItems[menuSize256] = 256;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            config = configService.LoadConfiguration();
            ApplyConfiguration();
            await LoadEmojiData();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            config.Favorites = favorites.ToList();
            configService.SaveConfiguration(config);
        }

        private void ApplyConfiguration()
        {
            UpdateVersionMenuCheck(config.EmojiVersion);
            UpdateSizeMenuCheck(config.PngSize);
            menuSaveIcon.IsChecked = config.SaveIcon;
            favorites = new ObservableCollection<EmojiItem>(config.Favorites);
        }

        private void UpdateVersionMenuCheck(string version)
        {
            foreach (var item in versionMenuItems)
            {
                item.Key.IsChecked = (item.Value == version);
            }
        }

        private void UpdateSizeMenuCheck(int size)
        {
            foreach (var item in sizeMenuItems)
            {
                item.Key.IsChecked = (item.Value == size);
            }
        }

        private async Task LoadEmojiData()
        {
            try
            {
                txtStatus.Text = "Loading emoji data...";
                Mouse.OverrideCursor = Cursors.Wait;

                emojiData = await emojiDataService.LoadEmojiDataAsync(config.EmojiVersion);
                PopulateUI();

                Mouse.OverrideCursor = null;
            }
            catch (Exception ex)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show($"Error loading emoji data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "Error loading data";
            }
        }

        private void PopulateUI()
        {
            tabControl.Items.Clear();

            // Add Favorites Tab first
            TabItem favTab = new TabItem { Header = "Favorites", Tag = "Favorites" };
            tabControl.Items.Add(favTab);

            int groupCount = 0;
            int subgroupCount = 0;
            int emojiCount = 0;

            foreach (var group in emojiData)
            {
                groupCount++;
                TabItem tab = new TabItem { Header = group.Key, Tag = group.Key };
                tabControl.Items.Add(tab);

                subgroupCount += group.Value.Count;
                foreach (var subgroup in group.Value)
                {
                    emojiCount += subgroup.Items.Count;
                }
            }

            if (tabControl.Items.Count > 0)
            {
                tabControl.SelectedIndex = 0;
                UpdateTreeView("Favorites");
            }

            txtStatus.Text = $"Groups: {groupCount} | Subgroups: {subgroupCount} | Emojis: {emojiCount}";
        }

        private void UpdateTreeView(string groupName)
        {
            treeView.Items.Clear();

            if (groupName == "Favorites")
            {
                TreeViewItem item = new TreeViewItem
                {
                    Header = "All Favorites",
                    Tag = new EmojiGroup { Subgroup = "Favorites", Items = favorites.ToList() }
                };
                treeView.Items.Add(item);
                item.IsSelected = true;
            }
            else if (emojiData.ContainsKey(groupName))
            {
                foreach (var subgroup in emojiData[groupName])
                {
                    TreeViewItem item = new TreeViewItem
                    {
                        Header = subgroup.Subgroup,
                        Tag = subgroup
                    };
                    treeView.Items.Add(item);
                }

                if (treeView.Items.Count > 0)
                {
                    var firstItem = treeView.Items[0] as TreeViewItem;
                    if (firstItem != null)
                    {
                        firstItem.IsSelected = true;
                    }
                }
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (tabControl.SelectedItem is TabItem tab && tab.Tag is string groupName)
            {
                UpdateTreeView(groupName);
            }
        }

        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (treeView.SelectedItem is TreeViewItem item && item.Tag is EmojiGroup group)
            {
                listView.ItemsSource = new ObservableCollection<EmojiItem>(group.Items);
            }
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (listView.SelectedItem is EmojiItem emoji)
            {
                SaveEmoji(emoji);
            }
        }

        private void SaveEmoji(EmojiItem emoji)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png",
                    FileName = SanitizeFileName(emoji.Name),
                    DefaultExt = "png"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string pngPath = saveFileDialog.FileName;
                    emojiRenderService.RenderEmojiToPNG(emoji.EmojiChar, pngPath, config.PngSize);

                    if (config.SaveIcon)
                    {
                        string iconPath = Path.ChangeExtension(pngPath, ".ico");
                        emojiRenderService.RenderEmojiToIcon(emoji.EmojiChar, iconPath, config.PngSize);
                    }

                    Title = $"EmojiServices - {emoji.EmojiChar}";
                    MessageBox.Show("Emoji saved successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving emoji: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string SanitizeFileName(string fileName)
        {
            char[] invalidChars = Path.GetInvalidFileNameChars();
            string sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
            return sanitized.Length > 100 ? sanitized.Substring(0, 100) : sanitized;
        }

        private void MenuCopyToClipboard_Click(object sender, RoutedEventArgs e)
        {
            if (listView.SelectedItem is EmojiItem emoji)
            {
                Clipboard.SetText(emoji.EmojiChar);
                MessageBox.Show("Emoji copied to clipboard!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MenuAddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            if (listView.SelectedItem is EmojiItem emoji)
            {
                if (!favorites.Any(f => f.CodePoint == emoji.CodePoint))
                {
                    favorites.Add(emoji);
                    MessageBox.Show("Added to favorites!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Refresh if currently viewing Favorites
                    if (tabControl.SelectedItem is TabItem tab && tab.Tag as string == "Favorites")
                    {
                        UpdateTreeView("Favorites");
                    }
                }
                else
                {
                    MessageBox.Show("This emoji is already in favorites!", "Info",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private async void MenuVersion_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is string version)
            {
                if (version != config.EmojiVersion)
                {
                    config.EmojiVersion = version;
                    UpdateVersionMenuCheck(version);
                    await LoadEmojiData();
                }
            }
        }

        private void MenuSize_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is string sizeStr)
            {
                if (int.TryParse(sizeStr, out int size))
                {
                    config.PngSize = size;
                    UpdateSizeMenuCheck(size);
                }
            }
        }

        private void MenuSaveIcon_Click(object sender, RoutedEventArgs e)
        {
            config.SaveIcon = menuSaveIcon.IsChecked;
        }

        private void MenuOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Emoji Test Files|*.txt|All Files|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string content = File.ReadAllText(openFileDialog.FileName);
                    // Parse and populate (reuse emojiDataService logic)
                    MessageBox.Show("File loaded successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening file: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void MenuExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}