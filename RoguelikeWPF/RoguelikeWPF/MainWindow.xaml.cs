
using RoguelikeWPF.Animation;
using RoguelikeWPF.Models;
using RoguelikeWPF.Models.Enums;
using RoguelikeWPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace RoguelikeWPF
{
    public partial class MainWindow : Window
    {
        private Player _player;
        private GameManager _game;
        private Item _loot;
        private bool _busy;
        private readonly Random _random = new Random();

        private List<Enemy> _enemies = new List<Enemy>();
        private CharacterAnimationController _playerAnim;
        private readonly CharacterAnimationController[] _enemyAnim =
            new CharacterAnimationController[3];

        private Image[] _enemyImages;
        private StackPanel[] _enemySlots;
        private TextBlock[] _enemyNames;
        private ProgressBar[] _enemyBars;
        private TextBlock[] _enemyHealth;

        public MainWindow()
        {
            InitializeComponent();
            InitializeEnemyControls();
            CreateNewGame();
            InitializeAnimations();
            InitializeInterface();
            InitializeButtons();
            Closed += OnClosed;
            StartNextEncounter();
        }

        private void CreateNewGame()
        {
            _player = new Player("Странник", 100, 100, 10, 5);
            _player.Inventory.AddItem(new HealPotion("Лечебное зелье", ItemRarity.Common));
            _player.Inventory.AddItem(new HealPotion("Лечебное зелье", ItemRarity.Common));
            _game = new GameManager(_player);
        }

        private void InitializeEnemyControls()
        {
            _enemyImages = new[] { EnemyImage1, EnemyImage2, EnemyImage3 };
            _enemySlots = new[] { EnemySlot1, EnemySlot2, EnemySlot3 };
            _enemyNames = new[] { EnemyName1, EnemyName2, EnemyName3 };
            _enemyBars = new[] { EnemyHealthBar1, EnemyHealthBar2, EnemyHealthBar3 };
            _enemyHealth = new[] { EnemyHealthText1, EnemyHealthText2, EnemyHealthText3 };
        }

        private void InitializeAnimations()
        {
            _playerAnim = new CharacterAnimationController(PlayerImage);
            _playerAnim.PlayCharacterAnimation("Player", "Idle", 250, true);
        }

        private void InitializeInterface()
        {
            EventLogList.ItemsSource = _game.EventLog.Messages;
            UpdatePlayerInterface();
            UpdateFloorAndTurn( 0);
            ClearEnemies();
            ChestRewardOverlay.Visibility = Visibility.Collapsed;
            SetBattleStatus("Экспедиция начинается...");
            AddLog("Вы спустились в затерянные катакомбы.");
            AddLog("Ваше приключение начинается.");
        }

        private void InitializeButtons()
        {
            AttackButton.Click += AttackButton_Click;
            DefenseButton.Click += DefenseButton_Click;
            PotionButton.Click += PotionButton_Click;
            KeepEquipmentButton.Click += KeepEquipmentButton_Click;
            EquipNewItemButton.Click += EquipNewItemButton_Click;
            TakeLootButton.Click += TakeLootButton_Click;
            RestartButton.Click += RestartButton_Click;
        }

        private void UpdatePlayerInterface()
        {
            PlayerHealthBar.Maximum = _player.MaxHP;
            PlayerHealthBar.Value = Math.Max(0, _player.CurrentHP);
            PlayerHealthText.Text = $"{_player.CurrentHP:0.#} / {_player.MaxHP:0.#} HP";
            PlayerAttackText.Text = _player.GetTotalAttack().ToString("0.##");
            PlayerDefenseText.Text = _player.GetTotalProtection().ToString("0.##");
            EquippedWeaponText.Text = _player.EquippedWeapon == null ? "Не экипировано" : _player.EquippedWeapon.Name;
            EquippedArmorText.Text = _player.EquippedArmor == null ? "Отсутствует" : _player.EquippedArmor.Name;
            PotionCountText.Text = _player.Inventory.Items.OfType<HealPotion>().Count().ToString();
        }

        private void UpdateFloorAndTurn(int turn)
        {
            
            TurnText.Text = turn.ToString("000");
        }

        private async void StartNextEncounter()
        {
            await StartNextEncounterAsync();
        }

        private async Task StartNextEncounterAsync()
        {
            if (_game.IsGameOver)
            {
                ShowGameOver();
                return;
            }

            _busy = true;
            SetButtonsEnabled(false);
            ClearEnemies();

            GameEvent gameEvent = _game.StartNextEvent();
            UpdateFloorAndTurn(_game.TurnNumber);

            if (gameEvent.Type == GameEventType.Chest)
            {
                await ShowLootAsync(gameEvent.Item);
                return;
            }

            _enemies = new List<Enemy>(gameEvent.Enemies);
            DisplayEnemies();

            if (gameEvent.Type == GameEventType.BossBattle)
                SetBattleStatus("БОСС: " + _enemies[0].Name);
            else
                SetBattleStatus("На вашем пути появились противники.");

            AddLog(gameEvent.Description);
            _busy = false;
            SetButtonsEnabled(true);
        }

        private async Task ShowLootAsync(Item item)
        {
            if (item == null) return;

            _loot = item;
            ChestRewardOverlay.Visibility = Visibility.Visible;
            LootItemImage.Visibility = Visibility.Collapsed;
            LootItemName.Visibility = Visibility.Collapsed;
            LootItemRarity.Visibility = Visibility.Collapsed;

            ChestImage.RenderTransformOrigin = new Point(0.5, 0.5);
            ScaleTransform chestScale = new ScaleTransform(0.8, 0.8);
            ChestImage.RenderTransform = chestScale;

            await AnimateScaleAsync(chestScale, 0.8, 1.15, 250);
            await AnimateScaleAsync(chestScale, 1.15, 1, 150);

            BitmapSource icon = ImageResource(LootSpriteKey(item));
            if (icon != null) LootItemImage.Source = icon;

            LootItemName.Text = item.Name;
            LootItemRarity.Text = RarityName(item.Rarity);
            LootItemStats.Text = item.GetStatsDescription();

            UpdateLootComparison(item);

            LootItemImage.Visibility = Visibility.Visible;
            LootItemName.Visibility = Visibility.Visible;
            LootItemRarity.Visibility = Visibility.Visible;

            TranslateTransform drop = new TranslateTransform(0, -45);
            LootItemImage.RenderTransform = drop;

            await Task.WhenAll(
                AnimateTransformAsync(drop, TranslateTransform.YProperty, -45, 0, 400),
                AnimateOpacityAsync(LootItemImage, 0, 1, 400));

            bool equipment = item is Weapon || item is Armor;
            KeepEquipmentButton.Visibility = equipment ? Visibility.Visible : Visibility.Collapsed;
            EquipNewItemButton.Visibility = equipment ? Visibility.Visible : Visibility.Collapsed;
            TakeLootButton.Visibility = item is HealPotion ? Visibility.Visible : Visibility.Collapsed;

            SetLootButtons(true);
            SetBattleStatus("Выберите, что сделать с найденным предметом.");
            AddLog("В сундуке найден предмет: " + item.Name);
            _busy = false;
        }

        private void UpdateLootComparison(Item item)
        {
            if (item is Weapon weapon)
            {
                Weapon current = _player.EquippedWeapon;
                CurrentEquipmentName.Text = current == null ? "Оружие не экипировано" : current.Name;
                CurrentEquipmentStats.Text = current == null ? "Нет бонуса атаки" : current.GetStatsDescription();

                int difference = weapon.AttackBonus - (current == null ? 0 : current.AttackBonus);
                LootComparisonText.Text = current == null
                    ? "Новое оружие даст +" + weapon.AttackBonus + " к атаке."
                    : difference > 0
                        ? "Новое оружие лучше на +" + difference + " к атаке."
                        : difference < 0
                            ? "Текущее оружие лучше на +" + Math.Abs(difference) + " к атаке."
                            : "Оба оружия имеют одинаковый бонус.";
            }
            else if (item is Armor armor)
            {
                Armor current = _player.EquippedArmor;
                CurrentEquipmentName.Text = current == null ? "Броня не экипирована" : current.Name;
                CurrentEquipmentStats.Text = current == null ? "Нет бонуса защиты" : current.GetStatsDescription();

                int difference = armor.DefenseBonus - (current == null ? 0 : current.DefenseBonus);
                LootComparisonText.Text = current == null
                    ? "Новая броня даст +" + armor.DefenseBonus + " к защите."
                    : difference > 0
                        ? "Новая броня лучше на +" + difference + " к защите."
                        : difference < 0
                            ? "Текущая броня лучше на +" + Math.Abs(difference) + " к защите."
                            : "Обе вещи имеют одинаковый бонус.";
            }
            else
            {
                CurrentEquipmentName.Text = "Расходуемый предмет";
                CurrentEquipmentStats.Text = "Зелья не занимают слот экипировки.";
                LootComparisonText.Text = "Зелье будет добавлено в инвентарь.";
            }
        }

        private string LootSpriteKey(Item item)
        {
            if (item is HealPotion) return "HealingPotion";

            if (item is Weapon)
            {
                switch (item.Rarity)
                {
                    case ItemRarity.Common: return "RustySword";
                    case ItemRarity.Uncommon: return "Axe";
                    case ItemRarity.Rare: return "KnightSword";
                    case ItemRarity.Epic: return "GreenMagicStaff";
                    case ItemRarity.Legendary: return "GoldenSword";
                }
            }

            if (item is Armor)
            {
                switch (item.Rarity)
                {
                    case ItemRarity.Common: return "CommonChainmailChestpiece";
                    case ItemRarity.Uncommon: return "CommonGambeson";
                    case ItemRarity.Rare: return "RarePlateChestpiece";
                    case ItemRarity.Epic: return "MagicWizardsTunic";
                    case ItemRarity.Legendary: return "LegendaryRoyalChestpiece";
                }
            }

            return null;
        }

        private string RarityName(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Common: return "Обычный";
                case ItemRarity.Uncommon: return "Необычный";
                case ItemRarity.Rare: return "Редкий";
                case ItemRarity.Epic: return "Эпический";
                case ItemRarity.Legendary: return "Легендарный";
                default: return "Неизвестный";
            }
        }

        private async void KeepEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            await FinishLootAsync(false);
        }

        private async void EquipNewItemButton_Click(object sender, RoutedEventArgs e)
        {
            await FinishLootAsync(true);
        }

        private async void TakeLootButton_Click(object sender, RoutedEventArgs e)
        {
            await FinishLootAsync(false);
        }

        private async Task FinishLootAsync(bool equip)
        {
            if (_busy || _loot == null) return;

            _busy = true;
            SetLootButtons(false);

            if (equip) EquipLoot(_loot);
            else if (_loot is HealPotion) AddLog("Зелье добавлено в инвентарь.");
            else AddLog("Вы оставили прежнюю экипировку. Предмет сохранён в инвентаре.");

            UpdatePlayerInterface();

            await AnimateOpacityAsync(LootItemImage, 1, 0, 180);
            ChestRewardOverlay.Visibility = Visibility.Collapsed;
            _loot = null;

            await StartNextEncounterAsync();
        }

        private void EquipLoot(Item item)
        {
            if (item is Weapon weapon)
            {
                Weapon old = _player.EquippedWeapon;
                if (!_player.Inventory.RemoveItem(weapon)) return;
                if (old != null) _player.Inventory.AddItem(old);
                _player.EquipWeapon(weapon);
                AddLog("Экипировано оружие: " + weapon.Name);
            }
            else if (item is Armor armor)
            {
                Armor old = _player.EquippedArmor;
                if (!_player.Inventory.RemoveItem(armor)) return;
                if (old != null) _player.Inventory.AddItem(old);
                _player.EquipArmor(armor);
                AddLog("Экипирована броня: " + armor.Name);
            }
        }

        private void SetLootButtons(bool enabled)
        {
            KeepEquipmentButton.IsEnabled = enabled;
            EquipNewItemButton.IsEnabled = enabled;
            TakeLootButton.IsEnabled = enabled;
        }

        private void DisplayEnemies()
        {
            ClearEnemyAnimations();

            for (int i = 0; i < _enemies.Count; i++)
            {
                Enemy enemy = _enemies[i];
                _enemySlots[i].Visibility = Visibility.Visible;
                _enemyImages[i].Visibility = Visibility.Visible;
                _enemyNames[i].Text = EnemyName(enemy).ToUpperInvariant();
                UpdateEnemyHealth(i, enemy);
                CreateEnemyAnimation(i, enemy);
            }

            EnemyCountText.Text = "Противников: " + _enemies.Count;
        }

        private string EnemyName(Enemy enemy)
        {
            if (enemy is VvgBoss) return "ВВГ";
            if (enemy is KowalskyBoss) return "Ковальский";
            if (enemy is ArchmageCppBoss) return "Архимаг C++";
            if (enemy is PestovBoss) return "Пестов С––";
            if (enemy is Goblin) return "Гоблин";
            if (enemy is Skeleton) return "Скелет";
            if (enemy is Mage) return "Маг";
            return enemy.Name;
        }

        private string BossPrefix(Enemy enemy)
        {
            if (enemy is VvgBoss) return "VvgBoss";
            if (enemy is KowalskyBoss) return "KowalskyBoss";
            if (enemy is ArchmageCppBoss) return "ArchmageBoss";
            if (enemy is PestovBoss) return "PestovBoss";
            return null;
        }

        private void CreateEnemyAnimation(int index, Enemy enemy)
        {
            _enemyAnim[index] = new CharacterAnimationController(_enemyImages[index]);
            string boss = BossPrefix(enemy);

            if (boss != null)
                _enemyAnim[index].PlayBossAnimation(boss, "Idle");
            else if (enemy is Goblin)
                _enemyAnim[index].PlayCharacterAnimation("Goblin", "Idle", 250, true);
            else if (enemy is Skeleton)
                _enemyAnim[index].PlayCharacterAnimation("Skeleton", "Idle", 250, true);
            else if (enemy is Mage)
                _enemyAnim[index].PlayCharacterAnimation("Mage", "Idle", 250, true);
        }

        private void UpdateEnemyHealth(int index, Enemy enemy)
        {
            _enemyBars[index].Maximum = enemy.MaxHP;
            _enemyBars[index].Value = Math.Max(0, enemy.CurrentHP);
            _enemyHealth[index].Text = $"{enemy.CurrentHP:0.#} / {enemy.MaxHP:0.#} HP";
        }

        private void UpdateBattlefield()
        {
            int alive = 0;
            for (int i = 0; i < _enemies.Count; i++)
            {
                UpdateEnemyHealth(i, _enemies[i]);
                if (_enemies[i].IsAlive) alive++;
            }
            EnemyCountText.Text = "Противников: " + alive;
        }

        private void ClearEnemyAnimations()
        {
            for (int i = 0; i < _enemyAnim.Length; i++)
            {
                if (_enemyAnim[i] != null)
                {
                    _enemyAnim[i].Dispose();
                    _enemyAnim[i] = null;
                }
            }
        }

        private void ClearEnemies()
        {
            ClearEnemyAnimations();
            for (int i = 0; i < _enemySlots.Length; i++)
            {
                _enemySlots[i].Visibility = Visibility.Collapsed;
                _enemyImages[i].Opacity = 1;
            }
            _enemies.Clear();
            EnemyCountText.Text = "Противников: 0";
        }

        private async void ExecutePlayerAction(PlayerAction action)
        {
            if (_busy) return;

            BattleSystem battle = _game.CurrentBattle;
            if (battle == null || battle.IsBattleOver) return;

            Enemy target = _enemies.FirstOrDefault(x => x.IsAlive);
            if (action == PlayerAction.Attack && target == null) return;

            HealPotion potion = null;
            if (action == PlayerAction.UseItem)
            {
                potion = _player.Inventory.Items.OfType<HealPotion>().FirstOrDefault();
                if (potion == null)
                {
                    AddLog("У вас нет лечебных зелий.");
                    return;
                }
                if (_player.CurrentHP >= _player.MaxHP)
                {
                    AddLog("Здоровье уже полностью восстановлено.");
                    return;
                }
            }

            _busy = true;
            SetButtonsEnabled(false);
            _player.CurrentAction = action;

            double targetHp = target == null ? 0 : target.CurrentHP;
            bool acted = _game.BeginBattleTurn(target, potion);

            if (!acted)
                AddLog("Вы заморожены и пропускаете ход.");
            else if (action == PlayerAction.Attack)
            {
                AddLog("Вы атаковали: " + EnemyName(target) + ".");
                await PlayPlayerAttackAsync();
                double damage = Math.Max(0, targetHp - target.CurrentHP);
                if (damage > 0) AddLog("Нанесено урона: " + damage.ToString("0.#"));
                int index = _enemies.IndexOf(target);
                if (damage > 0) await PlayEnemyHurtAsync(index, target);
                if (!target.IsAlive)
                {
                    AddLog(EnemyName(target) + " повержен.");
                    await PlayEnemyDeathAsync(index, target);
                }
            }
            else if (action == PlayerAction.Defend)
            {
                AddLog("Вы приготовились к защите.");
                await FlashAsync(PlayerImage, 0.55);
            }
            else if (action == PlayerAction.UseItem)
            {
                AddLog("Вы использовали лечебное зелье.");
                await FlashAsync(PlayerImage, 0.55);
            }

            UpdatePlayerInterface();
            UpdateBattlefield();

            foreach (Enemy enemy in _enemies)
            {
                if (battle.IsBattleOver || !_player.IsAlive) break;
                if (!enemy.IsAlive) continue;

                int index = _enemies.IndexOf(enemy);
                await PlayEnemyAttackAsync(index, enemy);

                double hp = _player.CurrentHP;
                _game.ExecuteEnemyAttack(enemy);
                if (_player.CurrentHP < hp)
                {
                    AddLog("Вы получили " + (hp - _player.CurrentHP).ToString("0.#") + " урона.");
                    await PlayPlayerHitAsync();
                }

                UpdatePlayerInterface();
                UpdateBattlefield();
            }

            BattleResult result = _game.CompleteBattleTurn();
            UpdatePlayerInterface();
            UpdateBattlefield();
            _busy = false;

            if (result == BattleResult.PlayerWon)
            {
                AddLog("Сражение завершено.");
                SetBattleStatus("Противники побеждены!");
                await Task.Delay(500);
                await StartNextEncounterAsync();
            }
            else if (result == BattleResult.PlayerLost)
                ShowGameOver();
            else
            {
                SetBattleStatus("Выберите следующее действие.");
                SetButtonsEnabled(true);
            }
        }

        private async Task PlayPlayerAttackAsync()
        {
            TranslateTransform move = Translate(PlayerImage);
            double start = move.X;
            await AnimateTransformAsync(move, TranslateTransform.XProperty, start, start + 35, 100);
            await AnimateTransformAsync(move, TranslateTransform.XProperty, start + 35, start, 130);
        }

        private async Task PlayEnemyAttackAsync(int index, Enemy enemy)
        {
            if (index < 0) return;
            string boss = BossPrefix(enemy);

            if (boss != null)
            {
                await _enemyAnim[index].PlayBossAttackAsync(boss, _random.Next(1, 4));
                if (enemy.IsAlive) _enemyAnim[index].PlayBossAnimation(boss, "Idle");
                return;
            }

            TranslateTransform move = Translate(_enemyImages[index]);
            double start = move.X;
            await AnimateTransformAsync(move, TranslateTransform.XProperty, start, start - 35, 120);
            await AnimateTransformAsync(move, TranslateTransform.XProperty, start - 35, start, 140);
        }

        private async Task PlayEnemyHurtAsync(int index, Enemy enemy)
        {
            string boss = BossPrefix(enemy);
            if (boss != null)
            {
                await _enemyAnim[index].PlayBossHurtAsync(boss);
                if (enemy.IsAlive) _enemyAnim[index].PlayBossAnimation(boss, "Idle");
            }
            else await FlashAsync(_enemyImages[index], 0.25);
        }

        private async Task PlayEnemyDeathAsync(int index, Enemy enemy)
        {
            string boss = BossPrefix(enemy);
            if (boss != null) await _enemyAnim[index].PlayBossDeathAsync(boss);
            else await AnimateOpacityAsync(_enemyImages[index], 1, 0, 350);
            _enemySlots[index].Visibility = Visibility.Collapsed;
        }

        private async Task PlayPlayerHitAsync()
        {
            _playerAnim.ShowCharacterFrame("PlayerHit");
            await Task.Delay(220);
            _playerAnim.PlayCharacterAnimation("Player", "Idle", 250, true);
        }

        private async Task FlashAsync(UIElement element, double low)
        {
            await AnimateOpacityAsync(element, 1, low, 150);
            await AnimateOpacityAsync(element, low, 1, 150);
        }

        private TranslateTransform Translate(UIElement element)
        {
            TranslateTransform value = element.RenderTransform as TranslateTransform;
            if (value == null)
                element.RenderTransform = value = new TranslateTransform();
            return value;
        }

        private BitmapSource ImageResource(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            return Application.Current.TryFindResource(key) as BitmapSource;
        }

        private Task AnimateTransformAsync(TranslateTransform target, DependencyProperty property, double from, double to, int ms)
        {
            TaskCompletionSource<bool> done = new TaskCompletionSource<bool>();
            DoubleAnimation animation = new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms));
            animation.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            animation.FillBehavior = FillBehavior.Stop;
            animation.Completed += (s, e) =>
            {
                target.BeginAnimation(property, null);
                target.SetValue(property, to);
                done.TrySetResult(true);
            };
            target.BeginAnimation(property, animation);
            return done.Task;
        }

        private Task AnimateOpacityAsync(UIElement target, double from, double to, int ms)
        {
            TaskCompletionSource<bool> done = new TaskCompletionSource<bool>();
            DoubleAnimation animation = new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms));
            animation.FillBehavior = FillBehavior.Stop;
            animation.Completed += (s, e) =>
            {
                target.BeginAnimation(UIElement.OpacityProperty, null);
                target.Opacity = to;
                done.TrySetResult(true);
            };
            target.BeginAnimation(UIElement.OpacityProperty, animation);
            return done.Task;
        }

        private Task AnimateScaleAsync(ScaleTransform target, double from, double to, int ms)
        {
            TaskCompletionSource<bool> done = new TaskCompletionSource<bool>();
            DoubleAnimation animation = new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms));
            animation.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            animation.Completed += (s, e) =>
            {
                target.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                target.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                target.ScaleX = target.ScaleY = to;
                done.TrySetResult(true);
            };
            target.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
            target.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
            return done.Task;
        }

        private void AddLog(string message)
        {
            _game.EventLog.Add(message);
        }

        private void SetBattleStatus(string message)
        {
            BattleStatusText.Text = message;
        }

        private void SetButtonsEnabled(bool enabled)
        {
            AttackButton.IsEnabled = enabled;
            DefenseButton.IsEnabled = enabled;
            PotionButton.IsEnabled = enabled;
        }

        private void ShowGameOver()
        {
            _busy = false;
            SetButtonsEnabled(false);
            ChestRewardOverlay.Visibility = Visibility.Collapsed;
            GameOverSummary.Text = "Ваш путь завершился на событии " + _game.TurnNumber + ".";
            GameOverOverlay.Visibility = Visibility.Visible;
            AddLog("Экспедиция окончена.");
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_busy) return;
            _playerAnim.Dispose();
            ClearEnemyAnimations();
            _loot = null;
            CreateNewGame();
            GameOverOverlay.Visibility = Visibility.Collapsed;
            ChestRewardOverlay.Visibility = Visibility.Collapsed;
            InitializeAnimations();
            InitializeInterface();
            StartNextEncounter();
        }

        private void AttackButton_Click(object sender, RoutedEventArgs e)
        {
            ExecutePlayerAction(PlayerAction.Attack);
        }

        private void DefenseButton_Click(object sender, RoutedEventArgs e)
        {
            ExecutePlayerAction(PlayerAction.Defend);
        }

        private void PotionButton_Click(object sender, RoutedEventArgs e)
        {
            ExecutePlayerAction(PlayerAction.UseItem);
        }

        private void OnClosed(object sender, EventArgs e)
        {
            _playerAnim?.Dispose();
            ClearEnemyAnimations();
        }
    }
}
