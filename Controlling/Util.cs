using System;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Util
{
    public class Util
    {
        public const string key = "dataget";

        public string Logo = @"
   ____            _             _ _ _             
  / ___|___  _ __ | |_ _ __ ___ | | (_)_ __   __ _ 
 | |   / _ \| '_ \| __| '__/ _ \| | | | '_ \ / _` |
 | |__| (_) | | | | |_| | | (_) | | | | | | | (_| |
  \____\___/|_| |_|\__|_|  \___/|_|_|_|_| |_|\__, |
                                             |___/ 
";

        public void RenderLogo()
        {
            string text = Logo;
            string[] lines = text.Split(new[] { Environment.NewLine, "\n" }, StringSplitOptions.None);

            int longestLine = 0;
            foreach (var line in lines)
            {
                if (line.Length > longestLine) longestLine = line.Length;
            }

            int startY = (Console.WindowHeight - lines.Length) / 2;

            for (int i = 0; i < lines.Length; i++)
            {
                int startX = (Console.WindowWidth - longestLine) / 2;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.SetCursorPosition(Math.Max(0, startX), Math.Max(0, startY + i) - Console.WindowHeight / 6);
                Console.WriteLine(lines[i]);
                string loadingText = "Loading..";

                Console.SetCursorPosition(Console.WindowWidth / 2 - loadingText.Length / 2, Console.WindowHeight / 2 + Console.WindowHeight / 4);
                Console.Write(loadingText);

                Console.ForegroundColor = ConsoleColor.White;
            }
        }

        public int GatherUserInformation()
        {
            Console.Clear();
            Console.Write("Key: ");
            string? inputKey = Console.ReadLine();
            if (inputKey == key)
            {
                return 1;
            }
            else
                return 0;
        }

        public void CloneData()
        {
            string pattern = @"^[a-zA-Z]\..+$";

            DriveInfo targetDrive = null;

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady)
                {
                    if (Regex.IsMatch(drive.VolumeLabel, pattern))
                    {
                        targetDrive = drive;
                        Console.WriteLine($"Found matching drive: {drive.VolumeLabel} ({drive.Name})");
                        break;
                    }
                }
            }

            if (targetDrive == null)
            {
                Console.WriteLine("No drive matching the pattern (e.g., 'm.frensch') was found.");
                return;
            }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string destinationPath = Path.Combine(baseDir, "data");

            try
            {
                if (!Directory.Exists(destinationPath))
                {
                    Directory.CreateDirectory(destinationPath);
                }

                Console.WriteLine("Cloning started...");
                CopyDirectory(targetDrive.RootDirectory.FullName, destinationPath);
                Console.WriteLine("Cloning finished successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            DirectoryInfo dir = new DirectoryInfo(sourceDir);

            foreach (FileInfo file in dir.GetFiles())
            {
                try
                {
                    string targetFilePath = Path.Combine(destDir, file.Name);
                    file.CopyTo(targetFilePath, true);
                }
                catch (UnauthorizedAccessException) {  }
            }

            foreach (DirectoryInfo subDir in dir.GetDirectories())
            {
                try
                {
                    string newDestinationDir = Path.Combine(destDir, subDir.Name);
                    Directory.CreateDirectory(newDestinationDir);
                    CopyDirectory(subDir.FullName, newDestinationDir);
                }
                catch (UnauthorizedAccessException) {  }
            }
        }
    }
}
