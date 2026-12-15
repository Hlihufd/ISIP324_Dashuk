
using RoguelikeWPF.Animation;
using RoguelikeWPF.Models;
using RoguelikeWPF.Models.Enums;
using RoguelikeWPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RoguelikeWPF
{
    public partial class MainWindow : Window
    {
        // GAME

        private Player _player;
        private GameManager _gameManager;

        private List<Enemy> _currentEnemies =
            new List<Enemy>();


        // ANIMATIONS

        private CharacterAnimationController _playerAnimation;

        private readonly CharacterAnimationController[] _enemyAnimations =
            new CharacterAnimationController[3];


        // ENEMY CONTROLS

        private Image[] _enemyImages;
        private StackPanel[] _enemySlots;
        private TextBlock[] _enemyNames;
        private ProgressBar[] _enemyHealthBars;
        private TextBlock[] _enemyHealthTexts;


        // CONSTRUCTOR

        public MainWindow()
        {
            InitializeComponent();

            InitializeEnemyControls();
            CreateNewGame();

            InitializeAnimations();
            InitializeInterface();
            InitializeButtons();

            Closed += MainWindow_Closed;

            StartNextEncounter();
        }


        // CREATE NEW GAME

        private void CreateNewGame()
        {
            _player = new Player(
                "Странник",
                100,
                100,
                10,
                5);

            // Two starting healing potions.

            _player.Inventory.AddItem(
                new HealPotion(
                    "Лечебное зелье",
                    ItemRarity.Common));

            _player.Inventory.AddItem(
                new HealPotion(
                    "Лечебное зелье",
                    ItemRarity.Common));

            _gameManager = new GameManager(_player);
        }


        // INITIALIZE ENEMY CONTROLS

        private void InitializeEnemyControls()
        {
            _enemyImages = new[]
            {
                EnemyImage1,
                EnemyImage2,
                EnemyImage3
            };

            _enemySlots = new[]
            {
                EnemySlot1,
                EnemySlot2,
                EnemySlot3
            };

            _enemyNames = new[]
            {
                EnemyName1,
                EnemyName2,
                EnemyName3
            };

            _enemyHealthBars = new[]
            {
                EnemyHealthBar1,
                EnemyHealthBar2,
                EnemyHealthBar3
            };

            _enemyHealthTexts = new[]
            {
                EnemyHealthText1,
                EnemyHealthText2,
                EnemyHealthText3
            };
        }


        // INITIALIZE ANIMATIONS

        private void InitializeAnimations()
        {
            _playerAnimation =
                new CharacterAnimationController(PlayerImage);

            _playerAnimation.PlayCharacterAnimation(
                "Player",
                "Idle",
                250,
                true);
        }


        // INITIALIZE INTERFACE

        private void InitializeInterface()
        {
            // Bind the new game's event log.

            EventLogList.ItemsSource =
                _gameManager.EventLog.Messages;

            UpdatePlayerInterface();

            UpdateFloorAndTurn(1, 0);

            ClearEnemies();

            SetBattleStatus("Экспедиция начинается...");

            AddLog("Вы спустились в затерянные катакомбы.");
            AddLog("Ваше приключение начинается.");
        }


        // INITIALIZE BUTTONS

        private void InitializeButtons()
        {
            AttackButton.Click += AttackButton_Click;
            DefenseButton.Click += DefenseButton_Click;
            PotionButton.Click += PotionButton_Click;

            RestartButton.Click += RestartButton_Click;
        }


        // PLAYER INTERFACE

        private void UpdatePlayerInterface()
        {
            UpdatePlayerHealth(
                _player.CurrentHP,
                _player.MaxHP);

            UpdatePlayerStats(
                _player.GetTotalAttack(),
                _player.GetTotalProtection());

            UpdateEquipment(
                _player.EquippedWeapon?.Name,
                _player.EquippedArmor?.Name);

            UpdatePotionCount();
        }


        // PLAYER HEALTH

        private void UpdatePlayerHealth(
            double currentHealth,
            double maximumHealth)
        {
            PlayerHealthBar.Maximum = maximumHealth;
            PlayerHealthBar.Value = currentHealth;

            PlayerHealthText.Text =
                $"{currentHealth:0.#} / {maximumHealth:0.#} HP";
        }


        // PLAYER STATS

        private void UpdatePlayerStats(
            double attack,
            double defense)
        {
            PlayerAttackText.Text = attack.ToString("0.##");
            PlayerDefenseText.Text = defense.ToString("0.##");
        }


        // PLAYER EQUIPMENT

        private void UpdateEquipment(
            string weaponName,
            string armorName)
        {
            EquippedWeaponText.Text =
                string.IsNullOrWhiteSpace(weaponName)
                    ? "Не экипировано"
                    : weaponName;

            EquippedArmorText.Text =
                string.IsNullOrWhiteSpace(armorName)
                    ? "Отсутствует"
                    : armorName;
        }


        // POTION COUNT

        private void UpdatePotionCount()
        {
            int count = _player.Inventory.Items
                .OfType<HealPotion>()
                .Count();

            PotionCountText.Text = count.ToString();
        }


        // FLOOR AND TURN

        private void UpdateFloorAndTurn(
            int floor,
            int turn)
        {
            FloorText.Text = floor.ToString("00");
            TurnText.Text = turn.ToString("000");
        }


        // START NEXT ENCOUNTER

        private void StartNextEncounter()
        {
            if (_gameManager.IsGameOver)
                return;

            ClearEnemies();

            GameEvent gameEvent;

            // Open chests automatically and continue
            // until the next battle.

            do
            {
                gameEvent = _gameManager.StartNextEvent();

                UpdateFloorAndTurn(
                    1,
                    _gameManager.TurnNumber);

                if (gameEvent.Type == GameEventType.Chest)
                {
                    AddLog("Вы открыли найденный сундук.");

                    ProcessLoot(gameEvent.Item);

                    UpdatePlayerInterface();

                    SetBattleStatus(
                        "Вы нашли предмет: " + gameEvent.Item.Name);
                }

            } while (gameEvent.Type == GameEventType.Chest);


            _currentEnemies =
                new List<Enemy>(gameEvent.Enemies);

            DisplayEnemies();

            if (gameEvent.Type == GameEventType.BossBattle)
            {
                SetBattleStatus(
                    "БОСС: " + _currentEnemies[0].Name);
            }
            else
            {
                SetBattleStatus(
                    "На вашем пути появились противники.");
            }

            SetButtonsEnabled(true);
        }


        // PROCESS LOOT

        private void ProcessLoot(Item item)
        {
            if (item == null)
                return;

            if (item is Weapon weapon)
            {
                if (_player.EquippedWeapon == null ||
                    weapon.AttackBonus >
                    _player.EquippedWeapon.AttackBonus)
                {
                    if (_player.EquippedWeapon != null)
                    {
                        _player.Inventory.AddItem(
                            _player.EquippedWeapon);
                    }

                    _player.Inventory.RemoveItem(weapon);

                    _player.EquipWeapon(weapon);

                    AddLog(
                        "Вы экипировали оружие: " + weapon.Name);

                    AddLog(
                        "Бонус атаки: +" + weapon.AttackBonus);
                }
                else
                {
                    AddLog(
                        "Найдено оружие: " + weapon.Name +
                        ". Оставлено в инвентаре.");
                }
            }
            else if (item is Armor armor)
            {
                if (_player.EquippedArmor == null ||
                    armor.DefenseBonus >
                    _player.EquippedArmor.DefenseBonus)
                {
                    if (_player.EquippedArmor != null)
                    {
                        _player.Inventory.AddItem(
                            _player.EquippedArmor);
                    }

                    _player.Inventory.RemoveItem(armor);

                    _player.EquipArmor(armor);

                    AddLog(
                        "Вы экипировали броню: " + armor.Name);

                    AddLog(
                        "Бонус защиты: +" + armor.DefenseBonus);
                }
                else
                {
                    AddLog(
                        "Найдена броня: " + armor.Name +
                        ". Оставлена в инвентаре.");
                }
            }
            else if (item is HealPotion)
            {
                AddLog("Получено лечебное зелье.");
            }
        }


        // DISPLAY ENEMIES

        private void DisplayEnemies()
        {
            ClearEnemyAnimations();

            for (int i = 0; i < _currentEnemies.Count; i++)
            {
                Enemy enemy = _currentEnemies[i];

                _enemySlots[i].Visibility = Visibility.Visible;

                _enemyNames[i].Text =
                    GetEnemyDisplayName(enemy).ToUpperInvariant();

                UpdateEnemyHealth(i, enemy);

                CreateEnemyAnimation(i, enemy);
            }

            EnemyCountText.Text =
                "Противников: " + _currentEnemies.Count;
        }


        // GET ENEMY DISPLAY NAME

        private string GetEnemyDisplayName(Enemy enemy)
        {
            if (enemy is VvgBoss ||
                enemy is KowalskyBoss ||
                enemy is ArchmageCppBoss ||
                enemy is PestovBoss)
            {
                return enemy.Name;
            }

            if (enemy is Goblin)
                return "Гоблин";

            if (enemy is Skeleton)
                return "Скелет";

            if (enemy is Mage)
                return "Маг";

            return enemy.Name;
        }


        // CREATE ENEMY ANIMATION

        private void CreateEnemyAnimation(
            int index,
            Enemy enemy)
        {
            _enemyAnimations[index] =
                new CharacterAnimationController(
                    _enemyImages[index]);

            if (enemy is VvgBoss)
            {
                _enemyAnimations[index].PlayBossAnimation(
                    "VvgBoss",
                    "Idle");
            }
            else if (enemy is KowalskyBoss)
            {
                _enemyAnimations[index].PlayBossAnimation(
                    "KowalskyBoss",
                    "Idle");
            }
            else if (enemy is ArchmageCppBoss)
            {
                _enemyAnimations[index].PlayBossAnimation(
                    "ArchmageBoss",
                    "Idle");
            }
            else if (enemy is PestovBoss)
            {
                _enemyAnimations[index].PlayBossAnimation(
                    "PestovBoss",
                    "Idle");
            }
            else if (enemy is Goblin)
            {
                _enemyAnimations[index].PlayCharacterAnimation(
                    "Goblin",
                    "Idle",
                    250,
                    true);
            }
            else if (enemy is Skeleton)
            {
                _enemyAnimations[index].PlayCharacterAnimation(
                    "Skeleton",
                    "Idle",
                    250,
                    true);
            }
            else if (enemy is Mage)
            {
                _enemyAnimations[index].PlayCharacterAnimation(
                    "Mage",
                    "Idle",
                    250,
                    true);
            }
            else
            {
                throw new InvalidOperationException(
                    "Неизвестный тип противника: " +
                    enemy.GetType().Name);
            }
        }


        // UPDATE ENEMY HEALTH

        private void UpdateEnemyHealth(
            int index,
            Enemy enemy)
        {
            _enemyHealthBars[index].Maximum = enemy.MaxHP;
            _enemyHealthBars[index].Value = enemy.CurrentHP;

            _enemyHealthTexts[index].Text =
                $"{enemy.CurrentHP:0.#} / {enemy.MaxHP:0.#} HP";
        }


        // UPDATE BATTLEFIELD

        private void UpdateBattlefield()
        {
            int aliveCount = 0;

            for (int i = 0; i < _currentEnemies.Count; i++)
            {
                Enemy enemy = _currentEnemies[i];

                UpdateEnemyHealth(i, enemy);

                if (enemy.IsAlive)
                    aliveCount++;
            }

            EnemyCountText.Text =
                "Противников: " + aliveCount;
        }


        // CLEAR ENEMY ANIMATIONS

        private void ClearEnemyAnimations()
        {
            for (int i = 0; i < _enemyAnimations.Length; i++)
            {
                if (_enemyAnimations[i] != null)
                {
                    _enemyAnimations[i].Dispose();
                    _enemyAnimations[i] = null;
                }
            }
        }


        // CLEAR ENEMIES

        private void ClearEnemies()
        {
            ClearEnemyAnimations();

            for (int i = 0; i < _enemySlots.Length; i++)
            {
                _enemySlots[i].Visibility =
                    Visibility.Collapsed;
            }

            _currentEnemies.Clear();

            EnemyCountText.Text = "Противников: 0";
        }


        // EVENT LOG

        private void AddLog(string message)
        {
            _gameManager.EventLog.Add(message);
        }


        // BATTLE STATUS

        private void SetBattleStatus(string message)
        {
            BattleStatusText.Text = message;
        }


        // BUTTONS STATE

        private void SetButtonsEnabled(bool enabled)
        {
            AttackButton.IsEnabled = enabled;
            DefenseButton.IsEnabled = enabled;
            PotionButton.IsEnabled = enabled;
        }


        // EXECUTE PLAYER ACTION

        private void ExecutePlayerAction(PlayerAction action)
        {
            BattleSystem battle = _gameManager.CurrentBattle;

            if (battle == null || battle.IsBattleOver)
                return;

            Enemy target = _currentEnemies
                .FirstOrDefault(enemy => enemy.IsAlive);

            if (action == PlayerAction.Attack && target == null)
                return;

            HealPotion potion = null;

            if (action == PlayerAction.UseItem)
            {
                potion = _player.Inventory.Items
                    .OfType<HealPotion>()
                    .FirstOrDefault();

                if (potion == null)
                {
                    AddLog("У вас нет лечебных зелий.");
                    return;
                }

                if (_player.CurrentHP >= _player.MaxHP)
                {
                    AddLog(
                        "Ваше здоровье уже полностью восстановлено.");
                    return;
                }
            }


            // Save values before the turn.

            bool wasFrozen = _player.IsFrozen;

            double playerHealthBefore = _player.CurrentHP;

            double targetHealthBefore =
                target == null ? 0 : target.CurrentHP;

            double expectedHealing =
                action == PlayerAction.UseItem
                    ? _player.MaxHP - _player.CurrentHP
                    : 0;


            // Execute the game turn.

            _player.CurrentAction = action;

            _gameManager.ExecuteBattleTurn(
                target,
                potion);


            // Describe the player's action.

            if (wasFrozen)
            {
                AddLog("Вы заморожены и пропускаете ход.");
            }
            else
            {
                switch (action)
                {
                    case PlayerAction.Attack:

                        AddLog(
                            "Вы атаковали: " +
                            GetEnemyDisplayName(target) + ".");

                        double damage = Math.Max(
                            0,
                            targetHealthBefore - target.CurrentHP);

                        if (damage > 0)
                        {
                            AddLog(
                                "Нанесено урона: " +
                                damage.ToString("0.#") + ".");
                        }

                        if (!target.IsAlive)
                        {
                            AddLog(
                                GetEnemyDisplayName(target) +
                                " повержен.");
                        }

                        break;

                    case PlayerAction.Defend:

                        AddLog("Вы приготовились к защите.");
                        break;

                    case PlayerAction.UseItem:

                        AddLog(
                            "Вы использовали лечебное зелье. " +
                            "Восстановлено " +
                            expectedHealing.ToString("0.#") +
                            " HP.");

                        break;
                }
            }


            // Calculate damage received.

            double effectiveHealing =
                action == PlayerAction.UseItem && !wasFrozen
                    ? expectedHealing
                    : 0;

            double receivedDamage = Math.Max(
                0,
                playerHealthBefore +
                effectiveHealing -
                _player.CurrentHP);

            if (receivedDamage > 0)
            {
                AddLog(
                    "Вы получили " +
                    receivedDamage.ToString("0.#") +
                    " урона.");
            }


            // Update interface.

            UpdatePlayerInterface();
            UpdateBattlefield();


            // Check battle result.

            switch (battle.Result)
            {
                case BattleResult.PlayerWon:

                    SetBattleStatus("Противники побеждены!");

                    AddLog("Сражение завершено.");

                    StartNextEncounter();

                    break;

                case BattleResult.PlayerLost:

                    SetBattleStatus(
                        "Вы погибли. Экспедиция окончена.");

                    ShowGameOver();

                    break;

                case BattleResult.InProgress:

                    SetBattleStatus(
                        "Выберите следующее действие.");

                    break;
            }
        }


        // SHOW GAME OVER

        private void ShowGameOver()
        {
            SetButtonsEnabled(false);

            GameOverSummary.Text =
                "Ваш путь завершился на событии " +
                _gameManager.TurnNumber + ".";

            GameOverOverlay.Visibility =
                Visibility.Visible;

            AddLog("Экспедиция окончена.");
        }


        // RESTART GAME

        private void RestartButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            _playerAnimation?.Dispose();

            ClearEnemyAnimations();

            CreateNewGame();

            GameOverOverlay.Visibility =
                Visibility.Collapsed;

            InitializeAnimations();
            InitializeInterface();

            StartNextEncounter();
        }


        // ATTACK BUTTON

        private void AttackButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ExecutePlayerAction(PlayerAction.Attack);
        }


        // DEFENSE BUTTON

        private void DefenseButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ExecutePlayerAction(PlayerAction.Defend);
        }


        // POTION BUTTON

        private void PotionButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ExecutePlayerAction(PlayerAction.UseItem);
        }


        // WINDOW CLOSING

        private void MainWindow_Closed(
            object sender,
            EventArgs e)
        {
            _playerAnimation?.Dispose();

            ClearEnemyAnimations();
        }
    }
}
