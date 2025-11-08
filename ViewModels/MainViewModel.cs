using MyFirstWpfApp.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstWpfApp.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private string _myText;

        public string MyText
        {
            get { return _myText; }
            set
            {
                //This is from Observable Object. 
                //It sets the value AND notifies the UI.
                SetProperty(ref _myText, value);
            }
        }

        public MainViewModel()
        {
            MyText = "Hello World";
        }
    }
}
