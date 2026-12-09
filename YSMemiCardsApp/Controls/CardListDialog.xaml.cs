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
                _cardService?.AddAsync(card).GetAwaiter().GetResult();
                _cardsViewList.Add(card);
                _cardListView.Refresh();
                ChangeButtonAvalability();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var card = cardListView.SelectedItem as Card;
            if (card != null)
            {
                var dialog = new CardEditDialog(card)
                {
                    Owner = Window.GetWindow(this)
                };

                var result = dialog.ShowDialog();
                if (result == true)
                {
                    _cardService?.UpdateAsync(card).GetAwaiter().GetResult();
                    _cardListView.Refresh();
                    ChangeButtonAvalability();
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
