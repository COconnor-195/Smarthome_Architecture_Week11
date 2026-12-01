using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    { 
        private string _filePath; 

        public string FilePath
        {
            get { return _filePath; }
            set { _filePath = value; }
        }

        public DeviceStorage(string csv_filePath)
        {
            this.FilePath = csv_filePath;
        }

        public bool FileExists()
        {
            return File.Exists(_filePath); 


        }






    }
}
