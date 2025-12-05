using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using System;

namespace pixelcafe.Presentation
{
    public sealed partial class MainPage : Page
    {
        private DispatcherTimer _clockTimer;
        private DispatcherTimer _orderTimer;
        private int _orderProgress;
        
        // Weather System
        private enum WeatherType { None, Rain, Snow, Night, Evening }
        private WeatherType _currentWeather = WeatherType.None;
        private DispatcherTimer _precipitationTimer;
        private Random _weatherRandom = new Random();
        private System.Collections.Generic.List<UIElement> _particles = new System.Collections.Generic.List<UIElement>();

        // Theme System
        private int _currentTheme = 0;
        private DispatcherTimer _themeTextTimer;

        // Music System
        private int _currentTrackIndex = 0;
        private string[] _tracks = { "8-BIT CHILL", "LO-FI BEATS", "RETRO WAVE", "SYNTH POP", "GAME OVER" };

        // Beanagotchi System
        private DispatcherTimer _beanTimer;
        private Random _beanRandom = new Random();
        private bool _isBeanBusy = false;
        private Storyboard _activeMoveStoryboard;
        private Storyboard _activeBobStoryboard;

        // Menu item data structure
        private class MenuItem
        {
            public string Name { get; set; }
            public string Icon { get; set; }
            public string Description { get; set; }
            public string Price { get; set; }
            public int Caffeine { get; set; }
            public int Sweetness { get; set; }
            public int Warmth { get; set; }
        }

        public MainPage()
        {
            this.InitializeComponent();
            this.Loaded += MainPage_Loaded;
            
            _beanTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            _beanTimer.Tick += BeanTimer_Tick;
            _beanTimer.Start();
        }

        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            StartAnimations();
            StartClock();
            GenerateStars(); // Prepare stars
        }

        private void StartClock()
        {
            // Update time display
            UpdateTime();

            _clockTimer = new DispatcherTimer();
            _clockTimer.Interval = TimeSpan.FromSeconds(1);
            _clockTimer.Tick += (s, e) => UpdateTime();
            _clockTimer.Start();
        }

        private void UpdateTime()
        {
            var now = DateTime.Now;
            TimeDisplay.Text = now.ToString("HH:mm");
        }

        private void StartAnimations()
        {
            // Start the blinking battery indicator animation
            try
            {
                if (Resources.TryGetValue("BlinkAnimation", out var resource) &&
                    resource is Storyboard storyboard)
                {
                    storyboard.Begin();
                }

                if (Resources.TryGetValue("VisualizerAnimation", out var vizResource) &&
                    vizResource is Storyboard vizStoryboard)
                {
                    vizStoryboard.Begin();
                }

                if (Resources.TryGetValue("CRTFlickerAnimation", out var crtResource) &&
                    crtResource is Storyboard crtStoryboard)
                {
                    crtStoryboard.Begin();
                }

                if (Resources.TryGetValue("FloatAnimation", out var floatResource) &&
                    floatResource is Storyboard floatStoryboard)
                {
                    floatStoryboard.Begin();
                }

                if (Resources.TryGetValue("TwinkleAnimation", out var twinkleResource) &&
                    twinkleResource is Storyboard twinkleStoryboard)
                {
                    twinkleStoryboard.Begin();
                }

                if (Resources.TryGetValue("MarqueeAnimation", out var marqueeResource) &&
                    marqueeResource is Storyboard marqueeStoryboard)
                {
                    marqueeStoryboard.Begin();
                }


            }
            catch
            {
                // Animation failed, continue without it
            }

            StartTypewriterEffect();
        }

        private void AppTitle_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (Resources.TryGetValue("GlitchAnimation", out var resource) && resource is Storyboard storyboard)
            {
                storyboard.Begin();
            }

            // Random text glitch effect
            var originalText = "RETRO CAFÉ";
            var random = new Random();
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            int ticks = 0;

            timer.Tick += (s, args) =>
            {
                if (ticks < 10) // Glitch for 500ms
                {
                    char[] buffer = new char[originalText.Length];
                    for (int i = 0; i < originalText.Length; i++)
                    {
                        buffer[i] = chars[random.Next(chars.Length)];
                    }
                    AppTitle.Text = new string(buffer);
                    AppTitle.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Red);
                    ticks++;
                }
                else
                {
                    AppTitle.Text = originalText;
                    AppTitle.Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["RetroBlack"];
                    timer.Stop();
                }
            };
            timer.Start();
        }

        private void BatteryPanel_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            _currentTheme++;
            if (_currentTheme > 3) _currentTheme = 0;
            ApplyTheme(_currentTheme);
        }

        private void ApplyTheme(int themeIndex)
        {
            // Helper to set color
            void SetColor(string resourceKey, Windows.UI.Color color)
            {
                if (Application.Current.Resources[resourceKey] is Microsoft.UI.Xaml.Media.SolidColorBrush brush)
                {
                    brush.Color = color;
                }
                // Also try Page resources if not in App
                if (Resources[resourceKey] is Microsoft.UI.Xaml.Media.SolidColorBrush pageBrush)
                {
                    pageBrush.Color = color;
                }
            }

            string themeName = "GAMEBOY";

            switch (themeIndex)
            {
                case 0: // GameBoy Green
                    SetColor("RetroGreen", Microsoft.UI.Colors.GreenYellow); // #9BBC0F approx
                    SetColor("RetroDarkGreen", Windows.UI.Color.FromArgb(255, 48, 98, 48)); // #306230
                    SetColor("RetroLightGreen", Windows.UI.Color.FromArgb(255, 139, 172, 15)); // #8BAC0F
                    SetColor("RetroBlack", Windows.UI.Color.FromArgb(255, 15, 56, 15)); // #0F380F
                    SetColor("RetroBeige", Windows.UI.Color.FromArgb(255, 232, 228, 201)); // #E8E4C9
                    themeName = "GAMEBOY";
                    break;
                case 1: // Amber
                    SetColor("RetroGreen", Microsoft.UI.Colors.Orange);
                    SetColor("RetroDarkGreen", Windows.UI.Color.FromArgb(255, 51, 34, 0));
                    SetColor("RetroLightGreen", Microsoft.UI.Colors.Gold);
                    SetColor("RetroBlack", Windows.UI.Color.FromArgb(255, 26, 16, 0));
                    SetColor("RetroBeige", Microsoft.UI.Colors.Wheat);
                    themeName = "AMBER";
                    break;
                case 2: // Cyber Blue
                    SetColor("RetroGreen", Microsoft.UI.Colors.Cyan);
                    SetColor("RetroDarkGreen", Windows.UI.Color.FromArgb(255, 0, 51, 51));
                    SetColor("RetroLightGreen", Microsoft.UI.Colors.LightCyan);
                    SetColor("RetroBlack", Windows.UI.Color.FromArgb(255, 0, 17, 17));
                    SetColor("RetroBeige", Microsoft.UI.Colors.Azure);
                    themeName = "CYBER";
                    break;
                case 3: // Matrix
                    SetColor("RetroGreen", Microsoft.UI.Colors.Lime);
                    SetColor("RetroDarkGreen", Windows.UI.Color.FromArgb(255, 0, 34, 0));
                    SetColor("RetroLightGreen", Microsoft.UI.Colors.LightGreen);
                    SetColor("RetroBlack", Microsoft.UI.Colors.Black);
                    SetColor("RetroBeige", Microsoft.UI.Colors.Honeydew);
                    themeName = "MATRIX";
                    break;
            }

            // Show Theme Name
            BatteryText.Text = $"THEME: {themeName}";
            BatteryText.Foreground = (Microsoft.UI.Xaml.Media.Brush)Resources["RetroGreen"];
            
            if (_themeTextTimer != null) _themeTextTimer.Stop();
            _themeTextTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _themeTextTimer.Tick += (s, args) =>
            {
                BatteryText.Text = "BATTERY";
                BatteryText.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Windows.UI.Color.FromArgb(255, 153, 153, 153)); // #999
                _themeTextTimer.Stop();
            };
            _themeTextTimer.Start();
        }

        private void MusicPlayer_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            _currentTrackIndex++;
            if (_currentTrackIndex >= _tracks.Length) _currentTrackIndex = 0;
            MusicTitle.Text = _tracks[_currentTrackIndex];
            
            // Animate scale punch
            if (sender is Border border)
            {
                var anim = new DoubleAnimation
                {
                    From = 0.9,
                    To = 1.0,
                    Duration = TimeSpan.FromMilliseconds(100),
                    EnableDependentAnimation = true
                };
                var scale = new ScaleTransform { CenterX = 100, CenterY = 25 };
                border.RenderTransform = scale;
                Storyboard.SetTarget(anim, scale);
                Storyboard.SetTargetProperty(anim, "ScaleX");
                var sb = new Storyboard();
                sb.Children.Add(anim);
                sb.Begin();
            }
        }

        // Beanagotchi Logic
        private void BeanTimer_Tick(object sender, object e)
        {
            if (_isBeanBusy) return;

            double rng = _beanRandom.NextDouble();

            // Random Idle Behavior
            if (rng > 0.8)
            {
                // Blink (Simulated by quick Eat sprite or just idle)
                // For pixel art, maybe just a small hop or tail wag?
                // Let's use Happy sprite briefly
                SetPetState("Happy");
                var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
                t.Tick += (s, args) => { if (!_isBeanBusy) SetPetState("Idle"); t.Stop(); };
                t.Start();
            }
            else if (rng > 0.6)
            {
                // Walk
                StartWalking();
            }
            else if (rng > 0.5)
            {
                 // Look around (Flip direction)
                 BeanScale.ScaleX *= -1;
            }
        }

        private void SetPetState(string state)
        {
            if (Sprite_Idle == null) return; // Safety check

            Sprite_Idle.Visibility = Visibility.Collapsed;
            Sprite_Walk.Visibility = Visibility.Collapsed;
            Sprite_Happy.Visibility = Visibility.Collapsed;
            Sprite_Eat.Visibility = Visibility.Collapsed;

            switch (state)
            {
                case "Walk": Sprite_Walk.Visibility = Visibility.Visible; break;
                case "Happy": Sprite_Happy.Visibility = Visibility.Visible; break;
                case "Eat": Sprite_Eat.Visibility = Visibility.Visible; break;
                default: Sprite_Idle.Visibility = Visibility.Visible; break;
            }
        }

        private void StartWalking()
        {
            _isBeanBusy = true;
            
            // 1. Decide target (range -70 to 70 relative to center)
            // Current X is in BeanTransform.TranslateX
            double currentX = BeanTransform.X;
            double targetX = _beanRandom.Next(-60, 60);
            
            // Don't walk if too close
            if (Math.Abs(targetX - currentX) < 10) 
            {
                _isBeanBusy = false;
                return;
            }

            double durationSeconds = Math.Abs(targetX - currentX) / 40.0; // Speed

            // 2. Face direction
            if (targetX > currentX) BeanScale.ScaleX = 1; // Right
            else BeanScale.ScaleX = -1; // Left

            // 3. Move Animation
            _activeMoveStoryboard = new Storyboard();
            var moveX = new DoubleAnimation 
            { 
                To = targetX, 
                Duration = TimeSpan.FromSeconds(durationSeconds),
                EnableDependentAnimation = true
            };
            Storyboard.SetTarget(moveX, BeanTransform);
            Storyboard.SetTargetProperty(moveX, "X"); // TranslateTransform.X

            // 4. Bobbing Animation (The "Walk")
            _activeBobStoryboard = new Storyboard();
            var bob = new DoubleAnimation
            {
                From = 0,
                To = -4,
                Duration = TimeSpan.FromMilliseconds(150),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EnableDependentAnimation = true
            };
            Storyboard.SetTarget(bob, BeanTransform);
            Storyboard.SetTargetProperty(bob, "Y"); // TranslateTransform.Y

            _activeMoveStoryboard.Children.Add(moveX);
            _activeBobStoryboard.Children.Add(bob);

            // Toggle sprite during walk
            SetPetState("Walk");

            _activeMoveStoryboard.Completed += (s, e) => 
            {
                StopBobbing();
                SetPetState("Idle");
                _isBeanBusy = false;
            };

            _activeBobStoryboard.Begin();
            _activeMoveStoryboard.Begin();
        }

        private void StopBobbing()
        {
            if (_activeBobStoryboard != null)
            {
                _activeBobStoryboard.Stop();
                BeanTransform.Y = 0; // Reset height
            }
        }

        private void Bean_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (_isBeanBusy) return;
            _isBeanBusy = true;

            SetPetState("Happy");
            if (Resources.TryGetValue("BeanShakeAnimation", out var resource) && resource is Storyboard sb)
            {
                sb.Begin();
            }
            ShowBeanStatus("!");
            ResetBeanFace(1000);
        }

        private void FeedBean_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (_isBeanBusy) return;
            _isBeanBusy = true;

            SetPetState("Happy");
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            t.Tick += (s, args) => 
            { 
                SetPetState("Eat"); // Chewing
                t.Stop(); 
                ResetBeanFace(2000);
            };
            t.Start();
            ShowBeanStatus("♥");
        }

        private void PlayBean_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (_isBeanBusy) return;
            // Zoomies!
            StartZoomies();
        }

        private void StartZoomies()
        {
            _isBeanBusy = true;
            SetPetState("Happy");
            ShowBeanStatus("WOOF!");

            // Run Right
            var sb = new Storyboard();
            var runRight = new DoubleAnimation { To = 60, Duration = TimeSpan.FromMilliseconds(300), EnableDependentAnimation = true };
            Storyboard.SetTarget(runRight, BeanTransform);
            Storyboard.SetTargetProperty(runRight, "X");

            var runLeft = new DoubleAnimation { To = -60, Duration = TimeSpan.FromMilliseconds(300), BeginTime = TimeSpan.FromMilliseconds(300), EnableDependentAnimation = true };
            Storyboard.SetTarget(runLeft, BeanTransform);
            Storyboard.SetTargetProperty(runLeft, "X");

            var runCenter = new DoubleAnimation { To = 0, Duration = TimeSpan.FromMilliseconds(300), BeginTime = TimeSpan.FromMilliseconds(600), EnableDependentAnimation = true };
            Storyboard.SetTarget(runCenter, BeanTransform);
            Storyboard.SetTargetProperty(runCenter, "X");

            sb.Children.Add(runRight);
            sb.Children.Add(runLeft);
            sb.Children.Add(runCenter);

            // Fast Bobbing
            _activeBobStoryboard = new Storyboard();
            var bob = new DoubleAnimation
            {
                From = 0,
                To = -8,
                Duration = TimeSpan.FromMilliseconds(80),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EnableDependentAnimation = true
            };
            Storyboard.SetTarget(bob, BeanTransform);
            Storyboard.SetTargetProperty(bob, "Y");

            sb.Completed += (s, args) => 
            {
                StopBobbing();
                SetPetState("Happy");
                ResetBeanFace(1000);
            };

            _activeBobStoryboard.Begin();
            sb.Begin();
        }

        private void ShowBeanStatus(string icon)
        {
            BeanStatus.Text = icon;
            BeanStatus.Visibility = Visibility.Visible;
            var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
            t.Tick += (s, args) => { BeanStatus.Visibility = Visibility.Collapsed; t.Stop(); };
            t.Start();
        }

        private void ResetBeanFace(int delayMs)
        {
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(delayMs) };
            t.Tick += (s, args) => 
            { 
                SetPetState("Idle"); 
                _isBeanBusy = false;
                t.Stop(); 
            };
            t.Start();
        }

        private void TimeDisplay_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            // Cycle Weather
            _currentWeather++;
            if ((int)_currentWeather > 4) _currentWeather = WeatherType.None;
            SetWeather(_currentWeather);
        }

        private void RootGrid_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (RootGrid.ActualWidth == 0 || RootGrid.ActualHeight == 0) return;

            var pointer = e.GetCurrentPoint(RootGrid);
            var pos = pointer.Position;
            var center = new Windows.Foundation.Point(RootGrid.ActualWidth / 2, RootGrid.ActualHeight / 2);

            // Holographic Tilt
            // Max tilt angle = 5 degrees
            double maxTilt = 5;
            double tiltX = ((pos.Y - center.Y) / center.Y) * -maxTilt; // Invert Y for natural feel
            double tiltY = ((pos.X - center.X) / center.X) * maxTilt;

            DeviceProjection.RotationX = tiltX;
            DeviceProjection.RotationY = tiltY;

            // Pixel Dust Trail
            SpawnSparkle(pos.X, pos.Y);
        }

        private void SpawnSparkle(double x, double y)
        {
            // Limit spawn rate
            if (_weatherRandom.NextDouble() > 0.3) return;

            var sparkle = new Microsoft.UI.Xaml.Shapes.Rectangle
            {
                Width = 4,
                Height = 4,
                Fill = new Microsoft.UI.Xaml.Media.SolidColorBrush(GetThemeColor()),
                Opacity = 1
            };

            Canvas.SetLeft(sparkle, x);
            Canvas.SetTop(sparkle, y);
            TrailCanvas.Children.Add(sparkle);

            // Animate
            var sb = new Storyboard();
            var fade = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(500)
            };
            Storyboard.SetTarget(fade, sparkle);
            Storyboard.SetTargetProperty(fade, "Opacity");

            var moveY = new DoubleAnimation
            {
                From = y,
                To = y + 20,
                Duration = TimeSpan.FromMilliseconds(500),
                EnableDependentAnimation = true
            };
            Storyboard.SetTarget(moveY, sparkle);
            Storyboard.SetTargetProperty(moveY, "(Canvas.Top)");

            sb.Children.Add(fade);
            sb.Children.Add(moveY);
            sb.Completed += (s, args) => TrailCanvas.Children.Remove(sparkle);
            sb.Begin();
        }

        private Windows.UI.Color GetThemeColor()
        {
             if (Resources.TryGetValue("RetroGreen", out var resource) && resource is Microsoft.UI.Xaml.Media.SolidColorBrush brush)
             {
                 return brush.Color;
             }
             return Microsoft.UI.Colors.GreenYellow;
        }

        private void SetWeather(WeatherType type)
        {
            // Reset
            PrecipitationCanvas.Children.Clear();
            _particles.Clear();
            if (_precipitationTimer != null) _precipitationTimer.Stop();
            StarField.Opacity = 0;
            EveningTint.Opacity = 0;

            switch (type)
            {
                case WeatherType.Rain:
                    StartRain();
                    break;
                case WeatherType.Snow:
                    StartSnow();
                    break;
                case WeatherType.Night:
                    StarField.Opacity = 1;
                    break;
                case WeatherType.Evening:
                    EveningTint.Opacity = 1;
                    break;
            }
        }

        private void GenerateStars()
        {
            for (int i = 0; i < 50; i++)
            {
                var star = new Microsoft.UI.Xaml.Shapes.Rectangle
                {
                    Width = 2,
                    Height = 2,
                    Fill = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White),
                    Opacity = _weatherRandom.NextDouble() * 0.5 + 0.5
                };
                Canvas.SetLeft(star, _weatherRandom.Next(0, 1000)); // Approx width
                Canvas.SetTop(star, _weatherRandom.Next(0, 800)); // Approx height
                StarField.Children.Add(star);
            }
        }

        private void StartRain()
        {
            for (int i = 0; i < 40; i++)
            {
                var drop = new Microsoft.UI.Xaml.Shapes.Rectangle
                {
                    Width = 2,
                    Height = 10,
                    Fill = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Blue),
                    Opacity = 0.6
                };
                Canvas.SetLeft(drop, _weatherRandom.Next(0, 1000));
                Canvas.SetTop(drop, _weatherRandom.Next(-800, 0));
                PrecipitationCanvas.Children.Add(drop);
                _particles.Add(drop);
            }

            _precipitationTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _precipitationTimer.Tick += PrecipitationTimer_Tick;
            _precipitationTimer.Start();
        }

        private void StartSnow()
        {
            for (int i = 0; i < 50; i++)
            {
                var flake = new Microsoft.UI.Xaml.Shapes.Ellipse
                {
                    Width = 4,
                    Height = 4,
                    Fill = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White),
                    Opacity = 0.8
                };
                Canvas.SetLeft(flake, _weatherRandom.Next(0, 1000));
                Canvas.SetTop(flake, _weatherRandom.Next(-800, 0));
                PrecipitationCanvas.Children.Add(flake);
                _particles.Add(flake);
            }

            _precipitationTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
            _precipitationTimer.Tick += PrecipitationTimer_Tick;
            _precipitationTimer.Start();
        }

        private void PrecipitationTimer_Tick(object sender, object e)
        {
            double speed = _currentWeather == WeatherType.Rain ? 15 : 3;
            
            foreach (var p in _particles)
            {
                double top = Canvas.GetTop(p);
                top += speed;
                if (top > 800) // Reset
                {
                    top = -20;
                    Canvas.SetLeft(p, _weatherRandom.Next(0, 1000));
                }
                Canvas.SetTop(p, top);
            }
        }



        private void StartTypewriterEffect()
        {
            var text = "Rest your weary eyes, traveler.\nPixel-perfect brews await.";
            SpecialDescriptionText.Text = "";
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            int index = 0;
            timer.Tick += (s, e) =>
            {
                if (index < text.Length)
                {
                    SpecialDescriptionText.Text += text[index];
                    index++;
                }
                else
                {
                    timer.Stop();
                }
            };
            timer.Start();
        }

        private void MenuItem_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border && border.Tag is string itemName)
            {
                ShowDetail(itemName);
            }
        }

        private void ShowDetail(string itemName)
        {
            // Get item data
            var item = GetMenuItemData(itemName);

            if (item != null)
            {
                // Update detail panel
                DetailTitle.Text = item.Name;
                DetailIcon.Source = new Microsoft.UI.Xaml.Media.Imaging.BitmapImage(new Uri(item.Icon));
                DetailDescription.Text = item.Description;
                DetailPrice.Text = item.Price;

                // Update stats progress bars
                CaffeineFillCol.Width = new GridLength(item.Caffeine, GridUnitType.Star);
                CaffeineEmptyCol.Width = new GridLength(100 - item.Caffeine, GridUnitType.Star);
                CaffeineValueText.Text = $"{item.Caffeine}%";

                SweetnessFillCol.Width = new GridLength(item.Sweetness, GridUnitType.Star);
                SweetnessEmptyCol.Width = new GridLength(100 - item.Sweetness, GridUnitType.Star);
                SweetnessValueText.Text = $"{item.Sweetness}%";

                WarmthFillCol.Width = new GridLength(item.Warmth, GridUnitType.Star);
                WarmthEmptyCol.Width = new GridLength(100 - item.Warmth, GridUnitType.Star);
                WarmthValueText.Text = $"{item.Warmth}%";

                // Show detail panel
                DetailPanel.Visibility = Visibility.Visible;
            }
        }

        private MenuItem GetMenuItemData(string itemName)
        {
            switch (itemName)
            {
                case "8-Bit Brew":
                    return new MenuItem { Name = "8-Bit Brew", Icon = "ms-appx:///Assets/pixel_coffee.png", Description = "Classic dark roast for late night coding.", Price = "3 CR", Caffeine = 80, Sweetness = 10, Warmth = 90 };
                case "Mega Mocha":
                    return new MenuItem { Name = "Mega Mocha", Icon = "ms-appx:///Assets/pixel_mocha.png", Description = "Chocolate infused power-up.", Price = "5 CR", Caffeine = 60, Sweetness = 80, Warmth = 70 };
                case "Glitch Donut":
                    return new MenuItem { Name = "Glitch Donut", Icon = "ms-appx:///Assets/pixel_donut.png", Description = "Sweet, sticky, and slightly unstable.", Price = "4 CR", Caffeine = 10, Sweetness = 100, Warmth = 40 };
                case "Pixel Latte":
                    return new MenuItem { Name = "Pixel Latte", Icon = "ms-appx:///Assets/pixel_latte.png", Description = "Smooth layers of milk and logic.", Price = "4 CR", Caffeine = 50, Sweetness = 40, Warmth = 60 };
                case "Cyber Croissant":
                    return new MenuItem { Name = "Cyber Croissant", Icon = "ms-appx:///Assets/pixel_croissant.png", Description = "Buttery layers of encrypted dough.", Price = "3 CR", Caffeine = 5, Sweetness = 30, Warmth = 80 };
                case "Retro Tea":
                    return new MenuItem { Name = "Retro Tea", Icon = "ms-appx:///Assets/pixel_tea.png", Description = "Calming leaf water for debugging.", Price = "2 CR", Caffeine = 40, Sweetness = 20, Warmth = 85 };
                default:
                    return new MenuItem { Name = "Unknown", Icon = "ms-appx:///Assets/pixel_coffee.png", Description = "Item not found.", Price = "0 CR", Caffeine = 0, Sweetness = 0, Warmth = 0 };
            }
        }

        private void MenuItem_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border && border.RenderTransform is ScaleTransform scale)
            {
                // Animate scale up
                var anim = new DoubleAnimation
                {
                    To = 1.1,
                    Duration = TimeSpan.FromMilliseconds(100)
                };
                Storyboard.SetTarget(anim, scale);
                Storyboard.SetTargetProperty(anim, "ScaleX");
                
                var animY = new DoubleAnimation
                {
                    To = 1.1,
                    Duration = TimeSpan.FromMilliseconds(100)
                };
                Storyboard.SetTarget(animY, scale);
                Storyboard.SetTargetProperty(animY, "ScaleY");

                var sb = new Storyboard();
                sb.Children.Add(anim);
                sb.Children.Add(animY);
                sb.Begin();
            }
        }

        private void MenuItem_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border && border.RenderTransform is ScaleTransform scale)
            {
                // Animate scale down
                var anim = new DoubleAnimation
                {
                    To = 1.0,
                    Duration = TimeSpan.FromMilliseconds(100)
                };
                Storyboard.SetTarget(anim, scale);
                Storyboard.SetTargetProperty(anim, "ScaleX");

                var animY = new DoubleAnimation
                {
                    To = 1.0,
                    Duration = TimeSpan.FromMilliseconds(100)
                };
                Storyboard.SetTarget(animY, scale);
                Storyboard.SetTargetProperty(animY, "ScaleY");

                var sb = new Storyboard();
                sb.Children.Add(anim);
                sb.Children.Add(animY);
                sb.Begin();
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            DetailPanel.Visibility = Visibility.Collapsed;
        }

        private void CloseDetail_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            // Close when clicking outside the detail box
            DetailPanel.Visibility = Visibility.Collapsed;
        }

        private void DetailContent_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            // Prevent closing when clicking inside the detail box
            e.Handled = true;
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            // Reset state
            _orderProgress = 0;
            OrderProgressFill.Width = new GridLength(0, GridUnitType.Star);
            OrderProgressEmpty.Width = new GridLength(100, GridUnitType.Star);
            OrderPercentText.Text = "0%";
            OrderStatusText.Text = "INITIATING...";
            // Reset Visuals
            FillingLiquid.Height = 0;
            SteamParticles.Opacity = 0;
            OrderCollectButton.Visibility = Visibility.Collapsed;
            CoinVisual.Visibility = Visibility.Collapsed; // Hide previous coin

            // Stop steam animation
            if (Resources.TryGetValue("SteamAnimation", out var resource) && resource is Storyboard storyboard)
            {
                storyboard.Stop();
            }

            // Show popup
            OrderPopup.Visibility = Visibility.Visible;
            DetailPanel.Visibility = Visibility.Collapsed; // Hide detail panel

            // Start timer
            if (_orderTimer == null)
            {
                _orderTimer = new DispatcherTimer();
                _orderTimer.Interval = TimeSpan.FromMilliseconds(50);
                _orderTimer.Tick += OrderTimer_Tick;
            }
            _orderTimer.Start();
        }

        private void OrderTimer_Tick(object sender, object e)
        {
            _orderProgress += 2; // Increment progress

            if (_orderProgress > 100)
            {
                _orderProgress = 100;
                _orderTimer.Stop();

                // Complete state
                OrderStatusText.Text = "BREW COMPLETE!";
                SteamParticles.Opacity = 1; // Show steam
                
                // Start steam animation
                if (Resources.TryGetValue("SteamAnimation", out var resource) && resource is Storyboard storyboard)
                {
                    storyboard.Begin();
                }

                OrderCollectButton.Visibility = Visibility.Visible;
            }
            else
            {
                // Update text based on progress
                if (_orderProgress < 30) OrderStatusText.Text = "GRINDING PIXELS...";
                else if (_orderProgress < 60) OrderStatusText.Text = "HEATING LOGIC GATES...";
                else if (_orderProgress < 90) OrderStatusText.Text = "POURING DATA...";
                else OrderStatusText.Text = "FINALIZING...";
            }

            // Update UI
            OrderProgressFill.Width = new GridLength(_orderProgress, GridUnitType.Star);
            OrderProgressEmpty.Width = new GridLength(100 - _orderProgress, GridUnitType.Star);
            OrderPercentText.Text = $"{_orderProgress}%";
            
            // Update Liquid Height (Max height approx 75)
            FillingLiquid.Height = (_orderProgress / 100.0) * 75;
        }

        private void OrderCollectButton_Click(object sender, RoutedEventArgs e)
        {
            OrderPopup.Visibility = Visibility.Collapsed;

            // Trigger Coin Animation
            CoinVisual.Visibility = Visibility.Visible;
            CoinVisual.Opacity = 1; // Reset opacity
            
            if (Resources.TryGetValue("CoinDropAnimation", out var resource) && resource is Storyboard storyboard)
            {
                storyboard.Stop(); // Reset animation
                storyboard.Begin();
            }
        }

        private void OrderPopup_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            // Prevent closing when clicking background
            e.Handled = true;
        }
    }
}
