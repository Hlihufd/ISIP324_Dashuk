using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace RoguelikeWPF.Animation
{
    internal sealed class SpriteAnimator : IDisposable
    {
        private readonly Image _image;
        private readonly DispatcherTimer _timer;

        private List<BitmapSource> _frames =
            new List<BitmapSource>();

        private int _currentFrame;
        private bool _isLooping;
        private bool _isDisposed;

        private TaskCompletionSource<bool> _completionSource;

        public event EventHandler AnimationCompleted;

        public bool IsPlaying => _timer.IsEnabled;

        public SpriteAnimator(Image image)
        {
            if (image == null)
                throw new ArgumentNullException(nameof(image));

            _image = image;

            _timer = new DispatcherTimer(
                DispatcherPriority.Render,
                _image.Dispatcher);

            _timer.Interval = TimeSpan.FromMilliseconds(150);
            _timer.Tick += OnTimerTick;
        }

        // Зацикленная или обычная анимация из отдельных кадров.
        public void PlayFrames(
            IEnumerable<BitmapSource> frames,
            TimeSpan frameInterval,
            bool loop = true)
        {
            StartAnimation(
                frames,
                frameInterval,
                loop,
                null);
        }

        // Одноразовая анимация с ожиданием завершения.
        public Task PlayFramesAsync(
            IEnumerable<BitmapSource> frames,
            TimeSpan frameInterval)
        {
            TaskCompletionSource<bool> completion =
                new TaskCompletionSource<bool>();

            StartAnimation(
                frames,
                frameInterval,
                false,
                completion);

            return completion.Task;
        }

        // Зацикленная или обычная анимация из спрайт-листа.
        public void PlaySpriteSheet(
            BitmapSource spriteSheet,
            int frameWidth,
            int frameHeight,
            int frameCount,
            TimeSpan frameInterval,
            bool loop = true)
        {
            List<BitmapSource> frames = SplitSpriteSheet(
                spriteSheet,
                frameWidth,
                frameHeight,
                frameCount);

            PlayFrames(frames, frameInterval, loop);
        }

        // Одноразовая анимация спрайт-листа.
        public Task PlaySpriteSheetAsync(
            BitmapSource spriteSheet,
            int frameWidth,
            int frameHeight,
            int frameCount,
            TimeSpan frameInterval)
        {
            List<BitmapSource> frames = SplitSpriteSheet(
                spriteSheet,
                frameWidth,
                frameHeight,
                frameCount);

            return PlayFramesAsync(frames, frameInterval);
        }

        private List<BitmapSource> SplitSpriteSheet(
            BitmapSource spriteSheet,
            int frameWidth,
            int frameHeight,
            int frameCount)
        {
            ThrowIfDisposed();
            VerifyDispatcherAccess();

            if (spriteSheet == null)
                throw new ArgumentNullException(nameof(spriteSheet));

            if (frameWidth <= 0)
                throw new ArgumentOutOfRangeException(nameof(frameWidth));

            if (frameHeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(frameHeight));

            if (frameCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(frameCount));

            if (frameHeight > spriteSheet.PixelHeight ||
                frameCount > spriteSheet.PixelWidth / frameWidth)
            {
                throw new ArgumentException(
                    "Размеры спрайт-листа не соответствуют параметрам кадров.");
            }

            List<BitmapSource> frames =
                new List<BitmapSource>(frameCount);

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

            return frames;
        }

        private void StartAnimation(
            IEnumerable<BitmapSource> frames,
            TimeSpan frameInterval,
            bool loop,
            TaskCompletionSource<bool> completion)
        {
            ThrowIfDisposed();
            VerifyDispatcherAccess();

            if (frames == null)
                throw new ArgumentNullException(nameof(frames));

            if (frameInterval <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(frameInterval));

            List<BitmapSource> frameList = frames.ToList();

            if (frameList.Count == 0)
                throw new ArgumentException(
                    "Анимация должна содержать хотя бы один кадр.");

            if (frameList.Any(frame => frame == null))
                throw new ArgumentException(
                    "Анимация содержит пустой кадр.");

            StopCurrentAnimation(true);

            _frames = frameList;
            _currentFrame = 0;
            _isLooping = loop;
            _completionSource = completion;

            _timer.Interval = frameInterval;

            _image.Source = _frames[0];

            if (_frames.Count == 1)
            {
                if (!_isLooping)
                    CompleteAnimation();

                return;
            }

            _timer.Start();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (_frames.Count == 0)
            {
                StopCurrentAnimation(false);
                return;
            }

            int nextFrame = _currentFrame + 1;

            if (nextFrame >= _frames.Count)
            {
                if (_isLooping)
                {
                    nextFrame = 0;
                }
                else
                {
                    // Последний кадр уже отображался целый интервал.
                    CompleteAnimation();
                    return;
                }
            }

            _currentFrame = nextFrame;
            _image.Source = _frames[_currentFrame];
        }

        private void CompleteAnimation()
        {
            _timer.Stop();

            TaskCompletionSource<bool> completion =
                _completionSource;

            _completionSource = null;

            completion?.TrySetResult(true);

            AnimationCompleted?.Invoke(this, EventArgs.Empty);
        }

        public void Stop(bool reset = false)
        {
            ThrowIfDisposed();
            VerifyDispatcherAccess();

            StopCurrentAnimation(true);

            if (reset && _frames.Count > 0)
            {
                _currentFrame = 0;
                _image.Source = _frames[0];
            }
        }

        private void StopCurrentAnimation(bool cancelAwaiter)
        {
            _timer.Stop();

            TaskCompletionSource<bool> completion =
                _completionSource;

            _completionSource = null;

            if (cancelAwaiter)
                completion?.TrySetCanceled();
        }

        private void VerifyDispatcherAccess()
        {
            if (!_image.Dispatcher.CheckAccess())
            {
                throw new InvalidOperationException(
                    "Анимации должны запускаться из UI-потока WPF.");
            }
        }

        private void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    nameof(SpriteAnimator));
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _timer.Stop();
            _timer.Tick -= OnTimerTick;

            _completionSource?.TrySetCanceled();
            _completionSource = null;

            _frames.Clear();

            _isDisposed = true;
        }
    }
}
