using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Toolkit.Uwp.Notifications;

namespace A05_78230288_Abdalla_Abdelgawwad
{
    public class Program
    {
        static void Main()
        {
            // Getting the Path of the temp Folder depending on the PC username
            string tempPath = $"C:\\Users\\{Environment.UserName}\\AppData\\Local\\Temp";

            // saving the size of the temp folder before deleting it's content
            long tempDirSizeBeforeDel = GetDirSize(tempPath);

            // Cleaning the temp folder 
            TempCleaner(tempPath);

            //Getting the size of the temp folder after deleting and the freed up space
            long tempDirSizeAfterDel = GetDirSize(tempPath);
            long totalFreeSpace = tempDirSizeBeforeDel - tempDirSizeAfterDel;

            //rounding the freed up space.
            (long, string) totalFreeSpaceRounded = SizeFormat(totalFreeSpace);

            // Getting the Free Space of Drive C Rounded 
            long cDriveFreeSpace = CDriveFreeSpace();
            (long, string) cDriveFreeSpaceRounded = SizeFormat(cDriveFreeSpace);

            //Showing the pop up notification 
            Notification(totalFreeSpaceRounded.Item1, totalFreeSpaceRounded.Item2, cDriveFreeSpaceRounded.Item1, cDriveFreeSpaceRounded.Item2);

            //To hold console for 5 seconds till notification appears
            System.Threading.Thread.Sleep(5000); 
        }

        #region Helping Function



        /// <summary>
        /// Creating a function to Calculate every file size in a dir and repeats itself to calculate subDirs files
        /// </summary> 
        /// <returns> Folder Size in Bytes</returns>
        static long GetDirSize(string path)
        {
            long size = 0;

            var dir = new DirectoryInfo(path);

            FileInfo[] files = dir.GetFiles();

            foreach (FileInfo file in files)
            {
                try
                {
                    size += file.Length;
                }
                catch
                {
                }
            }

            DirectoryInfo[] dirs = dir.GetDirectories();

            foreach (DirectoryInfo x in dirs)
            {
                try
                {
                    size += GetDirSize(x.FullName);
                }
                catch
                {
                }
            }

            return size;
        }


        /// <summary>
        /// Function To Get The Free Size Of Drive C:
        /// </summary>
        /// <returns>Free Size Of Drive C in Bytes</returns>
        public static long CDriveFreeSpace ()
        {
            DriveInfo CDrive = new DriveInfo("C");

            long freeSpace = CDrive.TotalFreeSpace;

            return freeSpace;
        }

        /// <summary>
        /// Varying The Size Depending on the size value
        /// </summary>
        /// <returns> size after being rounded </returns>
        public static (long size, string unit) SizeFormat(long size)
        {
            long x = 0;
            string unit = "";
            if (size < 1024)
            {
                x = size;
                unit = "Byte";
            }
            else if (size >= 1024 && size < 1048576)
            {
                x = size / 1024;
                unit = "KB";
            }

            else if (size >= 1048576 && size < 1073741824)
            {
                x = size / 1024 / 1024;
                unit = "MB";
            }
            else if (size >= 1073741824 && size < 1099511627776)
            {
                x = size / 1024 / 1024 / 1024;
                unit = "GB";
            }
            else if (size >= 1099511627776 && size < 1125899906842624)
            {
                x = size / 1024 / 1024 / 1024 / 1024;
                unit = "TB";
            }


            return (x, unit);
        }


        #endregion


        /// <summary>
        /// Function to delete every file and folder in temp folder
        /// </summary>
        public static void TempCleaner (string tempPath)
        {          
            
            DirectoryInfo tempDir = new DirectoryInfo(tempPath);

            foreach (FileInfo file in tempDir.GetFiles())
            {
                try
                {
                    file.Delete();
                }
                catch 
                {                    
                }
            }
            foreach (DirectoryInfo dir in tempDir.GetDirectories())
            {
                try
                {
                    dir.Delete(true);
                }
                catch 
                {                 
                }
            }
        }

        /// <summary>
        /// Function to Get a pop up notification to user telling him that tempFolder is cleaned and the freed up space
        /// </summary>
        public static void Notification (long freespace , string unit, long cDriveFreeSpace,string cDriveUnit)
        {
            ToastContentBuilder notification = new ToastContentBuilder();

            notification.AddText("Temp Cleaner App");
            notification.AddText($"Temp Folder is Cleaned, The size of the deleted files is : {freespace} {unit}\n" +
                $"The free space of Drive C ={cDriveFreeSpace} {cDriveUnit} ");           
            notification.AddText(DateTime.Now.ToString());

            notification.AddInlineImage(new Uri(Path.GetFullPath(".\\KAITECH.png")));

            notification.Show();
        }


    }
}
