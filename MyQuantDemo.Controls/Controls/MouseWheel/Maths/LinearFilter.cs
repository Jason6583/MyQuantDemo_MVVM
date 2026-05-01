namespace MyQuantDemo.Controls.MouseWheel.Maths
{
    public class DifferentialLinearFilter
    {
        public double Slope
        {
            get { return _se; }
        }
        public double YMax
        {
            get
            {
                return _ymax;
            }
        }
        public void NewInputDelta(double x1, double dy1, double smin)
        {
            if (DoubleEx.IsZero(dy1))
            {
                throw new ArgumentNullException("dy1");
            }
            double sm;
            if (double.IsNaN(_x))
            {
                sm = smin;
                _ymax = dy1;
            }
            else
            {
                var dx1 = x1 - _x;
                var y1 = CoerceY(_se * dx1);
                sm = Math.Max(smin, Math.Abs(_ymax / dx1));
                _ymax += dy1 - y1;
                // sub-sampling correction
                _dyc += y1 - _ys;
                _ys = 0;
                //Debug.WriteLine(string.Format("dx={0,7:F2}[ms], dy1={1,7:F2}, y1={2,7:F2}, ymax={3,7:F2}, slope={4,7:F2}", dx1 * 1000, dy1, y1, _ymax, _se));
            }
            _se = sm * Math.Sign(_ymax);
            _x = x1;
        }
        public double NextOutputDelta(double xs1)
        {
            var dxs1 = xs1 - _x;
            var ys1 = CoerceY(_se * dxs1);
            var dys1 = ys1 - _ys + _dyc;
            _dyc = 0;
            _ys = ys1;
            return dys1;
        }
        public override string ToString()
        {
            return string.Format("t={0,6:F3}, se={1,6:F2}, ymax={2,5:F2}, dyc={3,5:F2}, ys={4,5:F2}", _x, _se, _ymax, _dyc, _ys);
        }
        private double CoerceY(double y1)
        {
            return Math.Sign(_ymax) > 0 ? Math.Min(_ymax, y1) : Math.Max(_ymax, y1);
        }
        private double _x = double.NaN;
        private double _se;
        private double _ymax;
        private double _dyc;
        private double _ys;
    }
}
