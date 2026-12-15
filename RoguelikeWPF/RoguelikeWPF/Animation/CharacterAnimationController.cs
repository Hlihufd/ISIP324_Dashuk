
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace RoguelikeWPF.Animation
{
    public class CharacterAnimationController : IDisposable
    {
        private readonly SpriteAnimator _animator;
        private bool _isDisposed;

        // BOSS SPRITE SHEET INFORMATION

        private class SpriteSheetInfo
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


        // REGULAR CHARACTER ANIMATIONS

        public void PlayCharacterAnimation(
            string character,
            string animation,
            int intervalMs = 250,
            bool loop = true)
        {
            ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(character))
                throw new ArgumentException(
                    "Character name cannot be empty.",
                    nameof(character));

            if (string.IsNullOrWhiteSpace(animation))
                throw new ArgumentException(
                    "Animation name cannot be empty.",
                    nameof(animation));

            if (intervalMs <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(intervalMs));

            List<BitmapSource> frames = new List<BitmapSource>();

            for (int i = 0; i < 4; i++)
            {
                string resourceKey = character + animation + i;

                frames.Add(GetBitmapSource(resourceKey));
            }

            _animator.PlayFrames(
                frames,
                TimeSpan.FromMilliseconds(intervalMs),
                loop);
        }


        // SINGLE CHARACTER FRAME

        public void ShowCharacterFrame(string resourceKey)
        {
            ThrowIfDisposed();

            BitmapSource frame = GetBitmapSource(resourceKey);

            _animator.Stop();

            _animator.PlayFrames(
                new BitmapSource[] { frame },
                TimeSpan.FromMilliseconds(150),
                false);
        }


        // BOSS ANIMATIONS

        public void PlayBossAnimation(
            string bossPrefix,
            string animation,
            int intervalMs = 150,
            bool? loop = null)
        {
            ThrowIfDisposed();

            if (string.IsNullOrWhiteSpace(bossPrefix))
                throw new ArgumentException(
                    "Boss name cannot be empty.",
                    nameof(bossPrefix));

            if (string.IsNullOrWhiteSpace(animation))
                throw new ArgumentException(
                    "Animation name cannot be empty.",
                    nameof(animation));

            if (intervalMs <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(intervalMs));

            string resourceKey = bossPrefix + animation;

            SpriteSheetInfo info;

            if (!BossAnimations.TryGetValue(
                resourceKey,
                out info))
            {
                throw new ArgumentException(
                    "Unknown boss animation: " + resourceKey);
            }

            BitmapSource spriteSheet =
                GetBitmapSource(resourceKey);

            bool shouldLoop = loop.HasValue
                ? loop.Value
                : animation == "Idle";

            _animator.PlaySpriteSheet(
                spriteSheet,
                info.FrameWidth,
                info.FrameHeight,
                info.FrameCount,
                TimeSpan.FromMilliseconds(intervalMs),
                shouldLoop);
        }


        // LOAD RESOURCE

        private BitmapSource GetBitmapSource(string resourceKey)
        {
            object resource = Application.Current.TryFindResource(resourceKey);

            BitmapSource bitmap = resource as BitmapSource;

            if (bitmap == null)
            {
                throw new InvalidOperationException(
                    "Image resource not found: " + resourceKey);
            }

            return bitmap;
        }


        // CREATE BOSS ANIMATION CONFIGURATION

        private static Dictionary<string, SpriteSheetInfo>
            CreateBossAnimations()
        {
            Dictionary<string, SpriteSheetInfo> animations =
                new Dictionary<string, SpriteSheetInfo>();

            // VVG - Goblin Beast

            AddBossAnimation(animations, "VvgBossIdle", 48, 48, 6);
            AddBossAnimation(animations, "VvgBossAttack01", 64, 64, 8);
            AddBossAnimation(animations, "VvgBossAttack02", 64, 64, 9);
            AddBossAnimation(animations, "VvgBossAttack03", 64, 64, 14);
            AddBossAnimation(animations, "VvgBossHurt", 48, 48, 4);
            AddBossAnimation(animations, "VvgBossDeath", 48, 48, 10);


            // PESTOV - Ancient Skeleton

            AddBossAnimation(animations, "PestovBossIdle", 80, 80, 7);
            AddBossAnimation(animations, "PestovBossAttack01", 80, 80, 7);
            AddBossAnimation(animations, "PestovBossAttack02", 80, 80, 13);
            AddBossAnimation(animations, "PestovBossAttack03", 80, 80, 7);
            AddBossAnimation(animations, "PestovBossHurt", 80, 80, 4);
            AddBossAnimation(animations, "PestovBossDeath", 80, 80, 9);


            // ARCHMAGE CPP - Necromancer

            AddBossAnimation(animations, "ArchmageBossIdle", 48, 48, 6);
            AddBossAnimation(animations, "ArchmageBossAttack01", 48, 48, 7);
            AddBossAnimation(animations, "ArchmageBossAttack02", 48, 48, 7);
            AddBossAnimation(animations, "ArchmageBossAttack03", 48, 48, 12);
            AddBossAnimation(animations, "ArchmageBossHurt", 48, 48, 4);
            AddBossAnimation(animations, "ArchmageBossDeath", 48, 48, 11);


            // KOWALSKY - Skeleton King

            AddBossAnimation(animations, "KowalskyBossIdle", 48, 48, 6);
            AddBossAnimation(animations, "KowalskyBossAttack01", 64, 64, 10);
            AddBossAnimation(animations, "KowalskyBossAttack02", 128, 128, 4);
            AddBossAnimation(animations, "KowalskyBossAttack03", 64, 64, 12);
            AddBossAnimation(animations, "KowalskyBossHurt", 48, 48, 4);
            AddBossAnimation(animations, "KowalskyBossDeath", 48, 48, 13);

            return animations;
        }


        private static void AddBossAnimation(
            Dictionary<string, SpriteSheetInfo> animations,
            string resourceKey,
            int frameWidth,
            int frameHeight,
            int frameCount)
        {
            animations.Add(
                resourceKey,
                new SpriteSheetInfo(
                    frameWidth,
                    frameHeight,
                    frameCount));
        }


        // DISPOSE

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _animator.Dispose();

            _isDisposed = true;
        }


        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    nameof(CharacterAnimationController));
            }
        }
    }
}
