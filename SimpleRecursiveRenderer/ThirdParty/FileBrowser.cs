// Modified from @prime31 on Github
// https://gist.github.com/prime31/91d1582624eb2635395417393018016e

using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;
using ImGuiNET;
using System.IO;
using Num = System.Numerics;

namespace SimpleRecursiveRenderer
{
    public class FileBrowser
    {
        static readonly Dictionary<object, FileBrowser> _filePickers = new Dictionary<object, FileBrowser>();

        public string RootFolder;
        public string CurrentFolder;
        public string SelectedFile;
        public List<string> AllowedExtensions;
        public bool OnlyAllowFolders;

        public string type;

        public bool result;
        public string file_name;

        public static FileBrowser GetFolderPicker(object o, string startingPath, string type)
            => GetFilePicker(o, startingPath, type, null, true);

        public static FileBrowser GetFilePicker(object o, string startingPath, string type, string searchFilter = null, bool onlyAllowFolders = false)
        {
            if (File.Exists(startingPath))
            {
                startingPath = new FileInfo(startingPath).DirectoryName;
            }
            else if (string.IsNullOrEmpty(startingPath) || !Directory.Exists(startingPath))
            {
                startingPath = Environment.CurrentDirectory;
                if (string.IsNullOrEmpty(startingPath))
                    startingPath = AppContext.BaseDirectory;
            }

            if (!_filePickers.TryGetValue(o, out FileBrowser fp))
            {
                fp = new FileBrowser();
                fp.RootFolder = startingPath;
                fp.CurrentFolder = startingPath;
                fp.OnlyAllowFolders = onlyAllowFolders;

                fp.type = type;
                fp.file_name = "";

                if (searchFilter != null)
                {
                    if (fp.AllowedExtensions != null)
                        fp.AllowedExtensions.Clear();
                    else
                        fp.AllowedExtensions = new List<string>();

                    fp.AllowedExtensions.AddRange(searchFilter.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries));
                }

                _filePickers.Add(o, fp);
            }

            return fp;
        }

        public static void RemoveFilePicker(object o) => _filePickers.Clear();

        public bool Draw()
        {
            ImGui.Text("Current Folder: " + CurrentFolder); // Path.GetFileName(RootFolder) + CurrentFolder.Replace(RootFolder, ""));

            DriveInfo[] drives = DriveInfo.GetDrives();

            for (int i = 0; i < drives.Length; i++)
            {
                string name = drives[i].Name.Replace("\\", "/");

                if (i != 0)
                {
                    ImGui.SameLine();
                }

                if (ImGui.Button(name))
                {
                    RootFolder = name;
                    CurrentFolder = RootFolder;
                }
            }

            if (ImGui.BeginChildFrame(1, new Num.Vector2(400, 400)))
            {
                var di = new DirectoryInfo(CurrentFolder);
                if (di.Exists)
                {
                    if (di.Parent != null && CurrentFolder != RootFolder)
                    {
                        ImGui.PushStyleColor(ImGuiCol.Text, (uint)Color4.Yellow.ToArgb());
                        if (ImGui.Selectable("../", false, ImGuiSelectableFlags.DontClosePopups))
                            CurrentFolder = di.Parent.FullName;

                        ImGui.PopStyleColor();
                    }

                    var fileSystemEntries = GetFileSystemEntries(di.FullName);
                    foreach (var fse in fileSystemEntries)
                    {
                        if (Directory.Exists(fse))
                        {
                            var name = Path.GetFileName(fse);
                            ImGui.PushStyleColor(ImGuiCol.Text, (uint)Color4.Yellow.ToArgb());
                            if (ImGui.Selectable(name + "/", false, ImGuiSelectableFlags.DontClosePopups))
                                CurrentFolder = fse;
                            ImGui.PopStyleColor();
                        }
                        else
                        {
                            var name = Path.GetFileName(fse);
                            bool isSelected = SelectedFile == fse;
                            if (ImGui.Selectable(name, isSelected, ImGuiSelectableFlags.DontClosePopups))
                            {
                                SelectedFile = fse;

                                file_name = name;
                            }

                            if (ImGui.IsMouseDoubleClicked(0))
                            {
                                result = true;
                                ImGui.CloseCurrentPopup();
                            }
                        }
                    }
                }
            }
            ImGui.EndChildFrame();

            if (type == "save")
            {
                ImGui.PushItemWidth(400);
                if (ImGui.InputText("", ref file_name, 128, ImGuiInputTextFlags.None))
                {
                    SelectedFile = Path.Combine(CurrentFolder, file_name);
                }
                ImGui.PopItemWidth();
            }

            if (ImGui.Button("Cancel"))
            {
                result = false;

                return true;
            }

            string button_name = "";

            if (type == "save")
            {
                button_name = "Save";
            }
            else if (type == "open")
            {
                button_name = "Open";
            }

            if (file_name != "")
            {
                ImGui.SameLine();
                if (ImGui.Button(button_name))
                {
                    if (SelectedFile.Length < 3)
                    {
                        SelectedFile += ".srr";
                    }
                    else if (SelectedFile.Substring(SelectedFile.Length - 4, 4).ToLower() != ".srr")
                    {
                        SelectedFile += ".srr";
                    }

                    result = true;
                    ImGui.CloseCurrentPopup();
                }
            }

            return result;
        }

        bool TryGetFileInfo(string fileName, out FileInfo realFile)
        {
            try
            {
                realFile = new FileInfo(fileName);
                return true;
            }
            catch
            {
                realFile = null;
                return false;
            }
        }

        List<string> GetFileSystemEntries(string fullName)
        {
            var files = new List<string>();
            var dirs = new List<string>();

            foreach (var fse in Directory.GetFileSystemEntries(fullName, ""))
            {
                if (Directory.Exists(fse))
                {
                    dirs.Add(fse);
                }
                else if (!OnlyAllowFolders)
                {
                    if (AllowedExtensions != null)
                    {
                        var ext = Path.GetExtension(fse);
                        if (AllowedExtensions.Contains(ext))
                            files.Add(fse);
                    }
                    else
                    {
                        files.Add(fse);
                    }
                }
            }

            var ret = new List<string>(dirs);
            ret.AddRange(files);

            return ret;
        }
    }
}