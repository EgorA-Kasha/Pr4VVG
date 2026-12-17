using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Globalization;
using Pr4.Common.DTOs;

namespace Pr4VVG.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private int _productId;
        private bool _isAdmin;

        public Visibility AdminDeleteVisibility => _isAdmin ? Visibility.Visible : Visibility.Collapsed;

        public ProductPage(int productId, bool isAdmin)
        {
            _productId = productId;
            _isAdmin = isAdmin;
            InitializeComponent();
            if (_isAdmin)
                AdminEditPanel.Visibility = Visibility.Visible;
            if (_productId == 0)
            {
                ProductInfoPanel.Visibility = Visibility.Collapsed;
                AddToCartButton.Visibility = Visibility.Collapsed;
                AddToFavoritesButton.Visibility = Visibility.Collapsed;
                ReviewsSection.Visibility = Visibility.Collapsed;
                AdminPanelTitle.Text = "Добавление нового товара (Админ)";
                SaveChangesButton.Content = "Создать товар";
                EditStockBox.Text = "0";
            }
            LoadProduct();
        }

        private async void LoadProduct()
        {
            try
            {
                if (_isAdmin)
                {
                    var categories = await ApiClient.Instance.GetAsync<List<Category>>("api/category");
                    CategoryEditCombo.ItemsSource = categories;
                }

                if (_productId == 0)
                {
                    if (CategoryEditCombo.Items.Count > 0)
                        CategoryEditCombo.SelectedIndex = 0;
                    return;
                }

                var product = await ApiClient.Instance.GetAsync<Product?>($"api/product/{_productId}");
                DataContext = product;
                if (product.HasValue && _isAdmin)
                {
                    var p = product.Value;
                    EditNameBox.Text = p.Name;
                    EditPriceBox.Text = p.Price.ToString(CultureInfo.InvariantCulture);
                    EditDescriptionBox.Text = p.Description ?? "";
                    CategoryEditCombo.SelectedValue = p.Category?.Id;
                    EditImagePathBox.Text = p.ImagePath ?? "";
                    EditStockBox.Text = p.StockQuantity.ToString(CultureInfo.InvariantCulture);
                    EditItemsPerPackageBox.Text = p.ItemsPerPackage?.ToString(CultureInfo.InvariantCulture) ?? "";
                    EditIsAvailableCheck.IsChecked = p.IsAvailable;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в корзину");
                return;
            }
            try
            {
                await ApiClient.Instance.PutAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/cart/{_productId}", new CartLineNew { Count = 1 });
                MessageBox.Show("Товар добавлен в корзину");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в избранное");
                return;
            }
            try
            {
                await ApiClient.Instance.PostAsync($"api/user/{ApiClient.CurrentUser.Value.Id}/favorite", new FavoriteNew { Product = _productId });
                MessageBox.Show("Товар добавлен в избранное");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void AddReview_Click(object sender, RoutedEventArgs e)
        {
            if (!ApiClient.CurrentUser.HasValue)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы оставить отзыв");
                return;
            }
            var rating = ReviewRatingCombo.SelectedIndex + 1;
            if (rating < 1 || rating > 5)
            {
                MessageBox.Show("Выберите оценку от 1 до 5");
                return;
            }
            try
            {
                var comment = string.IsNullOrWhiteSpace(ReviewCommentBox.Text) ? null : ReviewCommentBox.Text.Trim();
                await ApiClient.Instance.PostAsync<Review>("api/review", new ReviewNew
                {
                    Product = _productId,
                    Rating = rating,
                    Comment = comment
                });
                ReviewCommentBox.Clear();
                MessageBox.Show("Отзыв добавлен");
                LoadProduct();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка добавления отзыва: {ex.Message}");
            }
        }

        private async void DeleteReview_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;
            if (sender is Button btn && btn.DataContext is Review review)
            {
                try
                {
                    await ApiClient.Instance.DeleteAsync($"api/review/{review.Id}");
                    LoadProduct();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления отзыва: {ex.Message}");
                }
            }
        }

        private async void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            var name = EditNameBox.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название товара");
                return;
            }
            var priceText = (EditPriceBox.Text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }
            if (!(CategoryEditCombo.SelectedValue is int categoryId))
            {
                MessageBox.Show("Выберите категорию");
                return;
            }
            if (!int.TryParse((EditStockBox.Text ?? "0").Trim(), out int stockQty) || stockQty < 0)
            {
                MessageBox.Show("Введите корректное количество на складе");
                return;
            }
            int? itemsPerPackage = null;
            if (!string.IsNullOrWhiteSpace(EditItemsPerPackageBox.Text))
            {
                if (!int.TryParse(EditItemsPerPackageBox.Text.Trim(), out int parsedPkg) || parsedPkg <= 0)
                {
                    MessageBox.Show("Введите корректное количество шт. в упаковке");
                    return;
                }
                itemsPerPackage = parsedPkg;
            }
            var description = string.IsNullOrWhiteSpace(EditDescriptionBox.Text) ? null : EditDescriptionBox.Text.Trim();
            var imagePath = (EditImagePathBox.Text ?? "").Trim();
            var isAvailable = EditIsAvailableCheck.IsChecked == true;

            try
            {
                if (_productId == 0)
                {
                    var created = await ApiClient.Instance.PostAsync<Product>("api/product", new ProductNew
                    {
                        Name = name,
                        Price = price,
                        Description = description,
                        Category = categoryId,
                        ImagePath = imagePath,
                        ItemsPerPackage = itemsPerPackage
                    });
                    if (stockQty != created.StockQuantity || isAvailable != created.IsAvailable)
                    {
                        await ApiClient.Instance.PatchAsync<Product>($"api/product/{created.Id}", new ProductPatch
                        {
                            StockQuantity = stockQty,
                            IsAvailable = isAvailable
                        });
                    }
                    MessageBox.Show("Товар создан");
                    NavigationService?.Navigate(new AdminPage());
                    return;
                }

                var req = new ProductPatch
                {
                    Name = name,
                    Price = price,
                    Description = description,
                    Category = categoryId,
                    ImagePath = imagePath,
                    StockQuantity = stockQty,
                    ItemsPerPackage = itemsPerPackage,
                    IsAvailable = isAvailable
                };
                await ApiClient.Instance.PatchAsync<Product>($"api/product/{_productId}", req);
                MessageBox.Show("Товар обновлен");
                LoadProduct();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                NavigationService?.Navigate(new CataloguePage());
            }
        }
    }
}
