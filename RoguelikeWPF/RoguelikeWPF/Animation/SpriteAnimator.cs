
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace RoguelikeWPF.Animation
{
    public class SpriteAnimator : IDisposable
    {
        private readonly Image _image;
        private readonly DispatcherTimer _timer;

        private List<BitmapSource> _frames;

        private int _currentFrame;
        private bool _isLooping;
        private bool _isDisposed;

        public SpriteAnimator(Image image)
        {
            if (image == null)
                throw new ArgumentNullException(nameof(image));

            _image = image;

            _frames = new List<BitmapSource>();

            _timer = new DispatcherTimer(
                DispatcherPriority.Render,
                _image.Dispatcher);

            _timer.Interval = TimeSpan.FromMilliseconds(150);
            _timer.Tick += OnTimerTick;
        }

        // ANIMATION FROM SEPARATE PNG FRAMES

        public void PlayFrames(
            IEnumerable<BitmapSource> frames,
            TimeSpan frameInterval,
            bool loop = true)
        {
            ThrowIfDisposed();

            if (frames == null)
                throw new ArgumentNullException(nameof(frames));

            List<BitmapSource> frameList = frames.ToList();

            if (frameList.Count == 0)
                throw new ArgumentException(
                    "Animation must contain at least one frame.");

            if (frameList.Any(frame => frame == null))
                throw new ArgumentException(
                    "Animation contains a null frame.");

            if (frameInterval <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(
                    nameof(frameInterval));

            _frames = frameList;

            StartAnimation(frameInterval, loop);
        }


        // ANIMATION FROM HORIZONTAL SPRITE SHEET

        public void PlaySpriteSheet(
            BitmapSource spriteSheet,
            int frameWidth,
            int frameHeight,
            int frameCount,
            TimeSpan frameInterval,
            bool loop = true)
        {
            ThrowIfDisposed();

            if (spriteSheet == null)
                throw new ArgumentNullException(nameof(spriteSheet));

            if (frameWidth <= 0 || frameHeight <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(frameWidth));

            if (frameCount <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(frameCount));

            if (frameCount > spriteSheet.PixelWidth / frameWidth ||
                frameHeight > spriteSheet.PixelHeight)
            {
                throw new ArgumentException(
                    "Sprite sheet dimensions do not match frame settings.");
            }

            List<BitmapSource> frames = new List<BitmapSource>();

            for (int i = 0; i < frameCount; i++)
            {
                CroppedBitmap frame = new CroppedBitmap(
                    spriteSheet,
                    new Int32Rect(
                        i * frameWidth,
                        0,
                        frameWidth,
                        frameHeight));

                if (frame.CanFreeze)
                    frame.Freeze();

                frames.Add(frame);
            }

            PlayFrames(frames, frameInterval, loop);
        }


        // START ANIMATION

        private void StartAnimation(
            TimeSpan frameInterval,
            bool loop)
        {
            _timer.Stop();

            _currentFrame = 0;
            _isLooping = loop;

            _timer.Interval = frameInterval;

            _image.Source = _frames[0];

            if (_frames.Count > 1)
                _timer.Start();
        }


        // CHANGE FRAME

        private void OnTimerTick(object sender, EventArgs e)
        {
            int nextFrame = _currentFrame + 1;

            if (nextFrame >= _frames.Count)
            {
                if (_isLooping)
                {
                    nextFrame = 0;
                }
                else
                {
                    _timer.Stop();
                    return;
                }
            }

            _currentFrame = nextFrame;

            _image.Source = _frames[_currentFrame];
        }


        // STOP ANIMATION

        public void Stop(bool reset = false)
        {
            ThrowIfDisposed();

            _timer.Stop();

            if (reset && _frames.Count > 0)
            {
                _currentFrame = 0;
                _image.Source = _frames[0];
            }
        }


        // DISPOSE

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _timer.Stop();
            _timer.Tick -= OnTimerTick;

            _isDisposed = true;
        }


        private void ThrowIfDisposed()
        {
            if (_isDisposed)
                throw new ObjectDisposedException(
                    nameof(SpriteAnimator));
        }
    }
}
