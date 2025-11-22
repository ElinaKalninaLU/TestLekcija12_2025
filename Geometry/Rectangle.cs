using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Geometry
{
    public class Rectangle: GeometryFigure, SQLiteClasses.IRectangle, INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler PropertyChanged;

        private int _height;

        public int Height
        {
            get { return _height; }
            set
            {
                if (value > 0)
                {
                    _height = value;
                    OnPropertyChanged();
                }

            }
        }

        private int _width;

        protected void OnPropertyChanged([CallerMemberName] string p = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        public int Width
        {
            get { return _width; }
            set
            {
                if (value > 0)
                {
                    _width = value;
                    OnPropertyChanged();
                }
            }
        }

        //Overrides
        public override string? ToString()
        {
            return base.ToString() + " Height: " + Height + " Width: " + Width;
        }

        private ColorEnum? myColor;
        public override ColorEnum? MyColor
        {
            get => myColor;
            set { myColor = value; OnPropertyChanged(); }
        }

        private string? name;
        public override string? Name
        {
            get => name;
            set { name = value; OnPropertyChanged(); }
        }
        public override int Perimeter()
        {
            return 2 * Height + 2 * Width;
        }

        [JsonIgnore]
        public override int Area => Height * Width;
    }
}
