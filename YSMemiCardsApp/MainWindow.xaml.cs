using Serilog;
using System.Windows;
using YSMemiCardsApp.Controls;
using YSMemiCardsApp.Data;
using YSMemiCardsApp.Service;

namespace YSMemiCardsApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ILogger _logger;
        private readonly CardService? _cardService;

        public MainWindow()
        {
            InitializeComponent();
#if DEBUG
            LogBuilder.Initialize("YSMemiCards", "YSMemiCards-debug");
#else
            LogBuilder.Initialize("YSMemiCards", "YSMemiCards");
#endif
            _logger ??= Log.ForContext<MainWindow>();

            ConnectionService.Initialize(DataSourceBuilder.BuildeDataSource("YSMemiCards", "YSMemiCards"), _logger);

            _cardService = new CardService(Log.Logger);

            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);
            if (fvi != null && fvi.FileVersion != null)
            {
                string version = fvi.FileVersion;
                Title = $"{Title} {version}";
            }
        }

        private void CardstMenuItemClick(object sender, RoutedEventArgs e)
        {
            new CardListDialog()
            {
                Owner = Window.GetWindow(this)
            }.ShowDialog();
        }

        private void StudyMenuItemClick(object sender, RoutedEventArgs e)
        {
            var cardsToStudy = BuildListToStudy;

            if (!cardsToStudy!.Any())
            {
                MessageBox.Show("No cards to study.", "Study Options", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Cards to study: {cardsToStudy!.Count()}\nDo you want to study?", "Study Options",
                MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            Window? owner = Window.GetWindow(this);
            foreach (var card in cardsToStudy)
            {
                var wordShownDialog = new AppMessageBox($"Word: {card.Word}\n\nPress OK to see the translation.")
                {
                    Owner = owner
                };
                wordShownDialog.ShowDialog();

                var responseDialog = new ResponseEvaluationDialog(card)
                {
                    Owner = owner
                };
                var studtRresult = responseDialog.ShowDialog();
                if (studtRresult == true)
                {
                    card.Level = responseDialog.DifficultyLevel;
                    card.LastTimeUsed = DateTime.Now;
                }

                _cardService?.UpdateAsync(card).GetAwaiter().GetResult();
            }
        }

        private IEnumerable<Card> BuildListToStudy
        {
            get
            {
                var configuration = Configuration.LoadFromFile();
                List<Card> cardsToStudy = [];
                var cards = _cardService?.GetCardsAsync().GetAwaiter().GetResult() ?? [];

                foreach (var card in cards)
                {
                    bool shouldStudyCard =
                        (card.LastTimeUsed == null)
                        || ((DateTime.Now - card.LastTimeUsed).Value.TotalDays > configuration!.FirstDays && card.Level < DifficultyLevel.Medium)   // Hard
                        || ((DateTime.Now - card.LastTimeUsed).Value.TotalDays > configuration!.SecondDays && card.Level < DifficultyLevel.Easy)    // Medium
                        || ((DateTime.Now - card.LastTimeUsed).Value.TotalDays > configuration!.ThirdDays);                                         // Easy
                    if (shouldStudyCard)
                    {
                        cardsToStudy.Add(card);
                    }
                }
                return cardsToStudy;
            }
        }

        private DateTime? GetNextStudyTime
        {
            get
            {
                var configuration = Configuration.LoadFromFile();
                DateTime? resultNextStudyTime = null;
                DateTime? nextStudyTime = null;
                var cards = _cardService?.GetCardsAsync().GetAwaiter().GetResult() ?? [];
                foreach (var card in cards)
                {
                    if (card.LastTimeUsed == null)
                    {
                        nextStudyTime = DateTime.Now;
                    }
                    else
                    {
                        nextStudyTime = card.Level switch
                        {
                            DifficultyLevel.Easy => card.LastTimeUsed.Value.AddDays(configuration!.ThirdDays),
                            DifficultyLevel.Medium => card.LastTimeUsed.Value.AddDays(configuration!.SecondDays),
                            DifficultyLevel.Hard => card.LastTimeUsed.Value.AddDays(configuration!.FirstDays),
                            _ => null
                        };
                    }

                    if (nextStudyTime != null && (resultNextStudyTime == null || nextStudyTime < resultNextStudyTime))
                    {
                        resultNextStudyTime = nextStudyTime;
                    }
                }

                if (resultNextStudyTime != null && resultNextStudyTime < DateTime.Now)
                {
                    resultNextStudyTime = DateTime.Now;
                }

                return resultNextStudyTime;
            }
        }

        private void ConfigurationMenuItemClick(object sender, RoutedEventArgs e)
        {
            var configuration = Configuration.LoadFromFile() ?? new Configuration();

            var dialog = new ConfigurationDialog()
            {
                Owner = Window.GetWindow(this),
                DataContext = configuration
            };

            var result = dialog.ShowDialog();
            if (result == true)
            {
                Configuration.SaveToFile(configuration);
            }
        }

        private void FindNextStudyTimeMenuItemClick(object sender, RoutedEventArgs e)
        {
            DateTime? nextStudyTime = GetNextStudyTime;
            MessageBox.Show(nextStudyTime != null ? $"Next study time: {nextStudyTime}" : "No cards to study.", "Next Study Time", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}