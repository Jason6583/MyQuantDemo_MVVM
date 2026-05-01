using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Controls;
using MyQuantDemo.Controls.MouseWheel.ComponentModel;
namespace MyQuantDemo.Controls.MouseWheel.Windows.Input
{
    public enum ScrollIncrementScaleType
    {
        Star,
        Unity,
    }
    [TypeConverter(typeof(MouseWheelScrollIncrementConverter))]
    public sealed class MouseWheelScrollIncrement : ObservableObject, IWeakEventListener, IEquatable<MouseWheelScrollIncrement>, ICloneable
    {
        public static readonly MouseWheelScrollIncrement StarLogicalDefault = new MouseWheelScrollIncrement(1, ScrollIncrementScaleType.Star);
        public static readonly MouseWheelScrollIncrement StarLogicalDefaultV = new MouseWheelScrollIncrement(1, ScrollIncrementScaleType.Star, Orientation.Vertical);
        public static readonly MouseWheelScrollIncrement StarLogicalDefaultH = new MouseWheelScrollIncrement(1, ScrollIncrementScaleType.Star, Orientation.Horizontal);

        public static readonly MouseWheelScrollIncrement LogicalDefault = new MouseWheelScrollIncrement(3, ScrollIncrementScaleType.Unity);
        public static readonly MouseWheelScrollIncrement LogicalDefaultV = new MouseWheelScrollIncrement(3, ScrollIncrementScaleType.Unity, Orientation.Vertical);
        public static readonly MouseWheelScrollIncrement LogicalDefaultH = new MouseWheelScrollIncrement(1, ScrollIncrementScaleType.Unity, Orientation.Horizontal);
        public static readonly MouseWheelScrollIncrement StarPhysicalDefault = new MouseWheelScrollIncrement(16, ScrollIncrementScaleType.Star);
        public static readonly MouseWheelScrollIncrement StarPhysicalDefaultV = new MouseWheelScrollIncrement(16, ScrollIncrementScaleType.Star, Orientation.Vertical);
        public static readonly MouseWheelScrollIncrement StarPhysicalDefaultH = new MouseWheelScrollIncrement(16, ScrollIncrementScaleType.Star, Orientation.Horizontal);

        public static readonly MouseWheelScrollIncrement PhysicalDefault = new MouseWheelScrollIncrement(48, ScrollIncrementScaleType.Unity);
        public static readonly MouseWheelScrollIncrement PhysicalDefaultV = new MouseWheelScrollIncrement(48, ScrollIncrementScaleType.Unity, Orientation.Vertical);
        public static readonly MouseWheelScrollIncrement PhysicalDefaultH = new MouseWheelScrollIncrement(48, ScrollIncrementScaleType.Unity, Orientation.Horizontal);

        public static MouseWheelScrollIncrement Parse(string s)
        {
            s = s.Trim();
            ScrollIncrementScaleType factorType = ScrollIncrementScaleType.Unity;
            double increment = 1.0;
            if (s.EndsWith("*"))
            {
                factorType = ScrollIncrementScaleType.Star;
                s = s.Substring(0, s.Length - 1).TrimEnd();
            }
            if (s.Length > 0 && !double.TryParse(s, out increment))
                throw new FormatException("ScrollIncrement format examples: 48, 16*, *, 0.5*");
            return new MouseWheelScrollIncrement(increment, factorType);
        }
        private readonly ScrollIncrementScaleType _scaleType;
        private int _scale = int.MinValue;
        private double _increment;
        private Func<int> _fetchScale;
        public MouseWheelScrollIncrement(double value, ScrollIncrementScaleType scaleType)
        {
            _scaleType = scaleType;
            _increment = value;
        }
        private MouseWheelScrollIncrement(double value, ScrollIncrementScaleType scaleType, Orientation orientation)
        {
            _scaleType = scaleType;
            _increment = value;
            Orientation = orientation;
        }
        public override string ToString()
        {
            if (ScaleType == ScrollIncrementScaleType.Star)
                return string.Format("{0}*", Increment);
            else
                return Increment.ToString();
        }
        public override int GetHashCode()
        {
            return ScaleType.GetHashCode() ^ Increment.GetHashCode() ^ Orientation.GetHashCode();
        }
        public override sealed bool Equals(object obj)
        {
            return Equals(obj as MouseWheelScrollIncrement);
        }
        public bool Equals(MouseWheelScrollIncrement other)
        {
            if (ReferenceEquals(this, other)) return true;
            if (other == null) return false;
            return ScaleType == other.ScaleType && DoubleEx.AreClose(Increment, other.Increment) && Orientation == other.Orientation;
        }
        object ICloneable.Clone() { return Clone(); }
        public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
        {
            if (managerType == typeof(UserPreferenceChangedEventManager))
                OnUserPreferenceChanged(sender, (UserPreferenceChangedEventArgs)e);
            else
                return false;
            return true;
        }
        public ScrollIncrementScaleType ScaleType
        {
            get { return _scaleType; }
        }
        public double Value
        {
            get { return Increment * Scale; }
        }
        public int Scale
        {
            get
            {
                if (_scale < 0)
                {
                    if (ScaleType == ScrollIncrementScaleType.Star)
                    {
                        if (_fetchScale == null)
                            throw new InvalidOperationException("Orientation should be called first");
                        _scale = _fetchScale();
                        UserPreferenceChangedEventManager.AddListener(this);
                    }
                    else
                        _scale = 1;
                }
                return _scale;
            }
            private set
            {
                Debug.Assert(value > 0);
                if (_scale == value) return;
                _scale = value;
                OnPropertyChanged("Scale", "Value");
            }
        }
        public double Increment
        {
            get { return _increment; }
            set
            {
                if (DoubleEx.AreClose(_increment, value)) return;
                _increment = value;
                OnPropertyChanged("Increment", "Value");
            }
        }
        internal Orientation Orientation
        {
            get
            {
                if (_fetchScale == FetchVerticalFactor)
                    return Orientation.Vertical;
                else if (_fetchScale == FetchHorizontalFactor)
                    return Orientation.Horizontal;
                else
                    throw new InvalidOperationException("Orientation still not initialized");
            }
            set
            {
                if (_fetchScale != null)
                {
                    if (Orientation == value) return;
                    throw new InvalidOperationException("Orientation can only be set once");
                }
                if (value == Orientation.Vertical)
                    _fetchScale = FetchVerticalFactor;
                else
                    _fetchScale = FetchHorizontalFactor;
            }
        }
        public static implicit operator double(MouseWheelScrollIncrement source) { return source.Value; }
        public MouseWheelScrollIncrement Clone()
        {
            return Clone(Orientation);
        }
        public MouseWheelScrollIncrement Clone(Orientation orientation)
        {
            return new MouseWheelScrollIncrement(_increment, _scaleType, orientation);
        }
        public MouseWheelScrollIncrement SetOrientation(Orientation orientation)
        {
            Orientation = orientation;
            return this;
        }
        private int GetScale()
        {
            if (ScaleType == ScrollIncrementScaleType.Unity)
                return 1;
            if (_fetchScale == null)
                throw new InvalidOperationException("Orientation should be set first");
            return _fetchScale();
        }
        private int FetchVerticalFactor()
        {
            return SystemParameters.WheelScrollLines;
        }
        private int FetchHorizontalFactor()
        {
            return SystemParametersEx.WheelScrollChars;
        }
        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.Mouse)
                Scale = GetScale();
        }
    }
    public class MouseWheelScrollIncrementConverter : StringableConverter<MouseWheelScrollIncrement>
    {
        protected override MouseWheelScrollIncrement Parse(string value) { return MouseWheelScrollIncrement.Parse(value); }
    }
}