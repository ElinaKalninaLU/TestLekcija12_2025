using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Geometry;
using SQLiteClasses;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MAUI_Piemers.ViewModel
{
    //Lai var izmantot Mvvm anotācijas tālāk
    [ObservableObject]
    public partial class RectanglesViewModelEF : IRectangleViewModel
    {
        private IAddFigure fc;
        private GeometryContext gc;

        public RectanglesViewModelEF() {
            fc = MyStaticItems.myDm.fc;
            gc = MyStaticItems.myDm.gc;
            refresh();
        }

        //Izveido Height publisku property ar change notification. 
        //Binding izmantojam Height
        [ObservableProperty]
        private int height = 0;

        [ObservableProperty]
        private int width = 0;

        [ObservableProperty]
        private string? name = "";

        //parādīs paziņojumu, kāda darbība paveikta
        [ObservableProperty]
        private string info = "";

        //poga Add vai Update
        [ObservableProperty]
        private string submitButtonText = "Add Rectangle";

        //saraksts ar taisnstūriem DB
        [ObservableProperty]
        private ObservableCollection<IRectangle> rectangleList = new ObservableCollection<IRectangle>();

        //izvēlētais taisnstūris, ko rediģēt
        [ObservableProperty]
        private IRectangle selectedRectangle;

        [ObservableProperty]
        private bool isDeleteVisible = false;

        [ObservableProperty]
        private string[] colorValues = Enum.GetNames(typeof(Geometry.ColorEnum));

        [ObservableProperty]
        private string selectedColor = ColorEnum.Black.ToString();

        private IRectangle UpdateRectangle = null;


        //izveido IRelayCommand addRectangleCommand { get; }
        //komandai pieliek delegātu uz šo metodi
        [RelayCommand]
        private void addRectangle()
        {
            if (UpdateRectangle is null)
            {
                //izvēlēto krāsu no string pārvērš par Enum
                var sc = Enum.Parse<ColorEnum>(SelectedColor);
                var r = new Rectangle() { Height = height, Width = width, Name=name, MyColor=sc };
                fc.Add(r);
                RectangleList.Add(r);
                Info = "Rectangle Added";
            }
            else
            {
                int index = RectangleList.IndexOf(UpdateRectangle);
                UpdateRectangle.Height = Height;
                UpdateRectangle.Width = Width;
                UpdateRectangle.Name = Name;
                UpdateRectangle.MyColor = Enum.Parse<Geometry.ColorEnum>(selectedColor);
                if (index >= 0)
                {
                    RectangleList[index] = UpdateRectangle;
                }
                    fc.Save();
                Info = "Rectangle updated!";
                endEdit();
            }
        //    refresh();
        }

        //dabū no DB aktuālo elementu sarakstu
        [RelayCommand]
        private void refresh()
        {
            RectangleList = new ObservableCollection<IRectangle>();
            foreach (var r in gc.Rectangles)
            {
                RectangleList.Add(r);
            }
        }

        //izdzēšam izvēlēto un pārejam uz pievienošanas režīmu
        [RelayCommand]
        private void delete()
        {
            if (UpdateRectangle != null)
            {
                Geometry.Rectangle? r = UpdateRectangle as Geometry.Rectangle;
                gc.Rectangles.Remove(r);
                gc.SaveChanges();
                RectangleList.Remove(r);
                Info = "Rectangle deleted!";
                endEdit();
            }
        }

        //pārslēdzamies no Edit modes uz Add modi
        private void endEdit()
        {
            UpdateRectangle = null;
            SelectedRectangle = null;
            SubmitButtonText = "Add Rectangle";
            IsDeleteVisible = false;
        }

        //pārslēdzamies no Add modes uz Edit modi
        private void startEdit()
        {
            SubmitButtonText = "Update Rectangle";
            IsDeleteVisible = true;
        }

        [RelayCommand]
        private void itemSelected()
        {
            if (SelectedRectangle != null)
            {
                Width = SelectedRectangle.Width;
                Height = SelectedRectangle.Height;
                Name = SelectedRectangle.Name;
                SelectedColor = SelectedRectangle.MyColor.ToString();
                if (SelectedRectangle is Rectangle)
                {
                    UpdateRectangle = (Rectangle)SelectedRectangle;
                }
                startEdit();
            }

        }

            //izvēlēts taisnstūris un sākam viņa labošanu
            [RelayCommand]
        private void itemSelectedParam(IRectangle r)
        {
            SelectedRectangle = r;
            itemSelected();
        }

    }
}
