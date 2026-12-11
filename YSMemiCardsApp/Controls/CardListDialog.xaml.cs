using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using YSMemiCardsApp.Data;
using YSMemiCardsApp.Service;

namespace YSMemiCardsApp.Controls
{
    /// <summary>
    /// Interaction logic for CardListDialog.xaml
    /// </summary>
    public partial class CardListDialog : Window
    {
        private readonly ObservableCollection<Card> _cardsViewList;
        private readonly ICollectionView _cardListView;

        private readonly CardService? _cardService;

        public CardListDialog()
        {
            InitializeComponent();

            _cardService = new CardService(Serilog.Log.Logger);
            _cardsViewList = new ObservableCollection<Card>(_cardService?.GetCardsAsync().GetAwaiter().GetResult() ?? []);
            cardListView.ItemsSource = _cardsViewList;
            _cardListView = CollectionViewSource.GetDefaultView(_cardsViewList);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var card = new Card()
            {
                CreatedAt = DateTime.Now,
            };

            var dialog = new CardEditDialog(card)
            {
                Owner = Window.GetWindow(this)
            };

            var result = dialog.ShowDialog();
            if (result == true)
            {
                var errorMessage = _cardService?.AddAsync(card).GetAwaiter().GetResult();
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    MessageBox.Show(errorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    _cardsViewList.Add(card);
                    _cardListView.Refresh();
                    ChangeButtonAvalability();
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var card = cardListView.SelectedItem as Card;
            

            if (card != null)
            {
                var editedCard = new Card // Создаем копию для редактирования
                {
                    Id = card!.Id,
                    Word = card!.Word,
                    Translations = card!.Translations,
                    CreatedAt = card!.CreatedAt,
                    LastTimeUsed = card?.LastTimeUsed,
                    Level = card!.Level
                };

                var dialog = new CardEditDialog(editedCard)
                {
                    Owner = Window.GetWindow(this)
                };

                var result = dialog.ShowDialog();
                if (result == true)
                {
                    var errorMessage = _cardService?.UpdateAsync(editedCard).GetAwaiter().GetResult();
                    if (!string.IsNullOrEmpty(errorMessage))
                    {
                        MessageBox.Show(errorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        card.Id = editedCard.Id;
                        card.Word = editedCard.Word;
                        card.Translations = editedCard.Translations;
                        card.LastTimeUsed = editedCard.LastTimeUsed;
                        card.Level = editedCard.Level;

                        _cardListView.Refresh();
                        ChangeButtonAvalability();
                    }
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var card = cardListView.SelectedItem as Card;
            if (card != null)
            {
                if (_cardsViewList.Remove(card))
                {
                    _cardService?.DeleteAsync(card).GetAwaiter().GetResult();
                    _cardListView.Refresh();
                    ChangeButtonAvalability();
                }
            }
        }

        private void CardListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ChangeButtonAvalability();
        }

        private void ChangeButtonAvalability()
        {
            if (cardListView.SelectedItem == null)
            {
                ButtonEdit.IsEnabled = false;
                ButtonDelete.IsEnabled = false;
            }
            else
            {
                ButtonEdit.IsEnabled = true;
                ButtonDelete.IsEnabled = true;
            }
        }
    }
}
