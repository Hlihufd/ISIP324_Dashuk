using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace RoguelikeWPF.Animation
{
    internal sealed class CharacterAnimationController : IDisposable
    {
        private readonly SpriteAnimator _animator;
        private bool _isDisposed;

        private sealed class SpriteSheetInfo
        {
            public int FrameWidth { get; private set; }
            public int FrameHeight { get; private set; }
            public int FrameCount { get; private set; }

            public SpriteSheetInfo(
                int frameWidth,
                int frameHeight,
                int frameCount)
            {
                FrameWidth = frameWidth;
                FrameHeight = frameHeight;
                FrameCount = frameCount;
            }
        }

        private static readonly Dictionary<string, SpriteSheetInfo>
            BossAnimations = CreateBossAnimations();

        public CharacterAnimationController(Image image)
        {
            if (image == null)
                throw new ArgumentNullException(nameof(image));

            _animator = new SpriteAnimator(image);
        }

        public bool IsPlaying => _animator.IsPlaying;

        // Обычные персонажи: пока в ресурсах для них есть только Idle.
        public void PlayCharacterAnimation(
            string character,
            string animation,
            int intervalMs = 250,
            bool loop = true)
        {
            ThrowIfDisposed();

            ValidateAnimationArguments(
                character,
                animation,
                intervalMs);

            if (!string.Equals(
                animation,
                "Idle",
                StringComparison.Ordinal))
            {
                throw new NotSupportedException(
                    "Для обычного персонажа отсутствует анимация: " +
                    character + animation);
            }

            List<BitmapSource> frames =
                new List<BitmapSource>();

            for (int i = 0; i < 4; i++)
            {
                frames.Add(
                    GetBitmapSource(character + animation + i));
            }

            _animator.PlayFrames(
                frames,
                TimeSpan.FromMilliseconds(intervalMs),
                loop);
        }

        // Отображение одного кадра, например PlayerHit.
        public void ShowCharacterFrame(string resourceKey)
        {
            ThrowIfDisposed();

            BitmapSource frame = GetBitmapSource(resourceKey);

            _animator.PlayFrames(
                new BitmapSource[] { frame },
                TimeSpan.FromMilliseconds(100),
                false);
        }

        // Зацикленная или одноразовая анимация босса.
        public void PlayBossAnimation(
            string bossPrefix,
            string animation,
            int intervalMs = 150,
            bool? loop = null)
        {
            ThrowIfDisposed();

            ValidateAnimationArguments(
                bossPrefix,
                animation,
                intervalMs);

            SpriteSheetInfo info =
                GetBossAnimationInfo(bossPrefix, animation);

            BitmapSource spriteSheet =
                GetBitmapSource(bossPrefix + animation);

            bool shouldLoop = loop ?? animation == "Idle";

            _animator.PlaySpriteSheet(
                spriteSheet,
                info.FrameWidth,
                info.FrameHeight,
                info.FrameCount,
                TimeSpan.FromMilliseconds(intervalMs),
                shouldLoop);
        }

        // Одноразовая анимация босса с ожиданием завершения.
        public Task PlayBossAnimationAsync(
            string bossPrefix,
            string animation,
            int intervalMs = 120)
        {
            ThrowIfDisposed();

            ValidateAnimationArguments(
                bossPrefix,
                animation,
                intervalMs);

            SpriteSheetInfo info =
                GetBossAnimationInfo(bossPrefix, animation);

            BitmapSource spriteSheet =
                GetBitmapSource(bossPrefix + animation);

            return _animator.PlaySpriteSheetAsync(
                spriteSheet,
                info.FrameWidth,
                info.FrameHeight,
                info.FrameCount,
                TimeSpan.FromMilliseconds(intervalMs));
        }

        public Task PlayBossAttackAsync(
            string bossPrefix,
            int attackNumber,
            int intervalMs = 120)
        {
            if (attackNumber < 1 || attackNumber > 3)
                throw new ArgumentOutOfRangeException(
                    nameof(attackNumber));

            string animation =
                "Attack" + attackNumber.ToString("00");

            return PlayBossAnimationAsync(
                bossPrefix,
                animation,
                intervalMs);
        }

        public Task PlayBossHurtAsync(
            string bossPrefix,
            int intervalMs = 120)
        {
            return PlayBossAnimationAsync(
                bossPrefix,
                "Hurt",
                intervalMs);
        }

        public Task PlayBossDeathAsync(
            string bossPrefix,
            int intervalMs = 120)
        {
            return PlayBossAnimationAsync(
                bossPrefix,
                "Death",
                intervalMs);
        }

        private SpriteSheetInfo GetBossAnimationInfo(
            string bossPrefix,
            string animation)
        {
            SpriteSheetInfo info;

            string key = bossPrefix + animation;

            if (!BossAnimations.TryGetValue(key, out info))
            {
                throw new ArgumentException(
                    "Неизвестная анимация босса: " + key);
            }

            return info;
        }

        private BitmapSource GetBitmapSource(string resourceKey)
        {
            object resource =
                Application.Current.TryFindResource(resourceKey);

            BitmapSource bitmap = resource as BitmapSource;

            if (bitmap == null)
            {
                throw new InvalidOperationException(
                    "Не найден ресурс изображения: " + resourceKey);
            }

            return bitmap;
        }

        private static void ValidateAnimationArguments(
            string character,
            string animation,
            int intervalMs)
        {
            if (string.IsNullOrWhiteSpace(character))
                throw new ArgumentException(
                    "Имя персонажа не может быть пустым.",
                    nameof(character));

            if (string.IsNullOrWhiteSpace(animation))
                throw new ArgumentException(
                    "Название анимации не может быть пустым.",
                    nameof(animation));

            if (intervalMs <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(intervalMs));
        }

        private static Dictionary<string, SpriteSheetInfo>
            CreateBossAnimations()
        {
            Dictionary<string, SpriteSheetInfo> animations =
                new Dictionary<string, SpriteSheetInfo>();

            // ВВГ — Goblin Beast.
            AddBossAnimations(
                animations,
                "VvgBoss",
                48, 48,
                64, 64,
                48, 48,
                6, 8, 9, 14, 4, 10);

            // Ковальский — Skeleton King.
            AddBossAnimations(
                animations,
                "KowalskyBoss",
                48, 48,
                64, 64,
                48, 48,
                6, 10, 4, 12, 4, 13);

            // Архимаг C++ — Necromancer.
            AddBossAnimations(
                animations,
                "ArchmageBoss",
                48, 48,
                48, 48,
                48, 48,
                6, 7, 7, 12, 4, 11);

            // Пестов — Ancient Skeleton.
            AddBossAnimations(
                animations,
                "PestovBoss",
                80, 80,
                80, 80,
                80, 80,
                7, 7, 13, 7, 4, 9);

            // Особый размер второй атаки Ковальского.
            animations["KowalskyBossAttack02"] =
                new SpriteSheetInfo(128, 128, 4);

            return animations;
        }

        private static void AddBossAnimations(
            Dictionary<string, SpriteSheetInfo> animations,
            string prefix,
            int idleWidth,
            int idleHeight,
            int attackWidth,
            int attackHeight,
            int hurtWidth,
            int hurtHeight,
            int idleFrames,
            int attack01Frames,
            int attack02Frames,
            int attack03Frames,
            int hurtFrames,
            int deathFrames)
        {
            animations.Add(
                prefix + "Idle",
                new SpriteSheetInfo(
                    idleWidth,
                    idleHeight,
                    idleFrames));

            animations.Add(
                prefix + "Attack01",
                new SpriteSheetInfo(
                    attackWidth,
                    attackHeight,
                    attack01Frames));

            animations.Add(
                prefix + "Attack02",
                new SpriteSheetInfo(
                    attackWidth,
                    attackHeight,
                    attack02Frames));

            animations.Add(
                prefix + "Attack03",
                new SpriteSheetInfo(
                    attackWidth,
                    attackHeight,
                    attack03Frames));

            animations.Add(
                prefix + "Hurt",
                new SpriteSheetInfo(
                    hurtWidth,
                    hurtHeight,
                    hurtFrames));

            animations.Add(
                prefix + "Death",
                new SpriteSheetInfo(
                    hurtWidth,
                    hurtHeight,
                    deathFrames));
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(CharacterAnimationController));
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _animator.Dispose();
            _isDisposed = true;
        }
    }
}
