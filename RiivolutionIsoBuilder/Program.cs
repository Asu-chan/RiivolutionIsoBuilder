using Eto.Forms;
using ExtensionMethods;
using System.Runtime.InteropServices;
using System.Text;

namespace RiivolutionIsoBuilder
{
  class Program
  {
    [STAThread]
    static void Main(string[] args)
    {
      using Application app = new(Eto.Platform.Detect);

      app.Initialized += (_, _) =>
      {
        _ = Task.Run(() =>
          {
            try
            {
              ConsoleProgram console = new();
              console.Main(args);
            }
            catch (Exception ex)
            {
              Console.Error.WriteLine(ex);
            }
            finally
            {
              app.AsyncInvoke(() => app.Quit());
            }
          });
      };

      // Keep the GTK event loop running on the main thread.
      app.Run();
    }
  }

  public class ConsoleProgram
  {
    public void Main(string[] args)
    {
      string ISOPath = "", xmlPath = "", outPath = "", singleChoice = "Ask", newTitleID = "", newGameName = "";
      bool isSilent = false, deleteISO = true, skipAllDone = false;
      int ignoreLevel = 0;
      if (args.Length > 0) // Arguments
      {
        if (args[0] == "-h" || args[0] == "--help" || args[0] == "/?")
        {
          Console.WriteLine("A tool to patch Nintendo Wii ISO files using Riivolution XML files.\r\n\r\n");
          Console.WriteLine("Usage: RiivolutionIsoBuilder [options]");
          Console.WriteLine("       RiivolutionIsoBuilder");
          Console.WriteLine("       You will be asked for missing filepath if not given through the options.\r\n\r\n");
          Console.WriteLine("Options: --input-rom               -> Sets the input rom file to the given filepath (Only .wbfs and .iso are supported)");
          Console.WriteLine("         --input-xml               -> Sets the input Riivolution patch xml file to the given filepath");
          Console.WriteLine("         --output                  -> Sets the output rom file to the given filepath (Only .wbfs and .iso are supported)");
          Console.WriteLine("         --silent                  -> Prevents from displaying any console outputs apart from the necessary ones");
          Console.WriteLine("         --always-single-choice    -> Enables any option that only has one choice");
          Console.WriteLine("         --never-single-choice     -> Disable any option that only has one choice");
          Console.WriteLine("         --title-id <TitleID>      -> Changes the TitleID of the output rom; Use periods in place of characters in the TitleID that shouldn't be replaced.");
          Console.WriteLine("         --game-name <Game name>   -> Changes the game name of the output rom; If the name you want to set contains spaces, put it between quotes.");
          Console.WriteLine("         --keep-extracted-iso      -> Prevents the temporary extracted patched rom folder from being deleted at the end of the build process");
          Console.WriteLine("         --ignore-warnings         -> If the builder hits any warning, it'll be ignored and building will proceed [USE IF YOU KNOW WHAT YOU ARE DOING]");
          Console.WriteLine("         --ignore-errors           -> If the builder hits any error or warning, it'll be ignored and building will proceed [USE IF YOU KNOW WHAT YOU ARE DOING]");
          return;
        }

        if (args.Contains("--input-rom"))
        {
          string inputPath = args[Array.IndexOf(args, "--input-rom") + 1].Trim();
          if (inputPath.EndsWith(".iso") || inputPath.EndsWith(".wbfs"))
          {
            string fullPath = Path.GetFullPath(inputPath);
            if (File.Exists(fullPath))
              ISOPath = fullPath;
            else
              Console.WriteLine("Input rom file does not exist");
          }
          else
            Console.WriteLine("Invalid input rom file");
        }

        if (args.Contains("--input-xml"))
        {
          string inputPath = args[Array.IndexOf(args, "--input-xml") + 1].Trim();
          if (inputPath.EndsWith(".xml"))
          {
            string fullPath = Path.GetFullPath(inputPath);
            if (File.Exists(fullPath))
              xmlPath = fullPath;
            else
              Console.WriteLine("Input xml file does not exist");
          }
          else
            Console.WriteLine("Invalid input xml file");
        }

        if (args.Contains("--output"))
        {
          string outputPath = args[Array.IndexOf(args, "--output") + 1].Trim();
          if (outputPath.EndsWith(".iso") || outputPath.EndsWith(".wbfs"))
          {
            string fullPath = Path.GetFullPath(outputPath);
            outPath = fullPath;
          }
          else
            Console.WriteLine("Invalid output rom file");
        }

        if (args.Contains("--silent"))
        {
          isSilent = true;
          Console.WriteLine("Silent Mode: true");
        }

        if (args.Contains("--skip-all-done")) // Not putting this in the help page, it's just for my personal use
        {
          skipAllDone = true;
          Console.WriteLine("Skip All Done: true");
        }

        if (args.Contains("--always-single-choice"))
        {
          singleChoice = "Always";
        }
        else if (args.Contains("--never-single-choice"))
        {
          singleChoice = "Never";
        }

        if (args.Contains("--title-id"))
        {
          newTitleID = args[Array.IndexOf(args, "--title-id") + 1];
          if (newTitleID.Length != 6) { Console.WriteLine("Invalid TitleID " + newTitleID + "."); return; }
          Console.WriteLine("TitleID Change: " + newTitleID);
        }

        if (args.Contains("--game-name"))
        {
          newGameName = args[Array.IndexOf(args, "--game-name") + 1];
          Console.WriteLine("Game name Change: " + newGameName);
        }

        if (args.Contains("--keep-extracted-iso"))
        {
          deleteISO = false;
        }


        if (args.Contains("--ignore-errors"))
        {
          Console.WriteLine("Ignore Errors & Warnings: true");
          ignoreLevel = 2;
        }
        else if (args.Contains("--ignore-warnings"))
        {
          Console.WriteLine("Ignore Warnings: true");
          ignoreLevel = 1;
        }
      }

      FileFilter[] dialogFilters;
      string? path;

      if (string.IsNullOrWhiteSpace(ISOPath))
      {
        // First dialog: Open the rom file
        Console.WriteLine("Please select an ISO/WBFS file to patch.");

        dialogFilters = [
          new("Nintendo Wii ISO Rom File", ".iso"),
          new("Nintendo Wii WBFS Rom File", ".wbfs"),
          new("All files", "*")
        ];


        path = FileDialogBuilder.FileDialogManager(FileDialogBuilder.FileDialogType.OPEN_FILE, "Please select an ISO/WBFS file to patch.", dialogFilters);
        if (string.IsNullOrWhiteSpace(path))
        {
          Console.WriteLine("ISO selecting cancelled. Closing...");
          return;
        }

        ISOPath = path;
      }

      if (string.IsNullOrWhiteSpace(xmlPath))
      {
        //Second Dialog: Open the XML File
        Console.WriteLine("Please select a Riivolution XML file.");

        dialogFilters = [
          new("Riivolution Extensible Markup Language File", ".xml"),
          new("All files", "*")
        ];

        path = FileDialogBuilder.FileDialogManager(FileDialogBuilder.FileDialogType.OPEN_FILE, "Please select a Riivolution XML file.", dialogFilters);
        if (string.IsNullOrWhiteSpace(path))
        {
          Console.WriteLine("XML selecting cancelled. Closing...");
          return;
        }

        xmlPath = path;
      }

      if (string.IsNullOrWhiteSpace(outPath))
      {
        // Last dialog: Save the output rom file
        Console.WriteLine("Please select an ISO/WBFS file to patch.");

        dialogFilters = [
          new("Nintendo Wii ISO Rom File", ".iso"),
          new("Nintendo Wii WBFS Rom File", ".wbfs"),
          new("All files", "*")
        ];

        path = FileDialogBuilder.FileDialogManager(FileDialogBuilder.FileDialogType.SAVE_FILE, "Please select an ISO/WBFS file to patch.", dialogFilters);
        if (string.IsNullOrWhiteSpace(path))
        {
          Console.WriteLine("ISO/WBFS saving cancelled. Closing...");
          return;
        }

        outPath = path;
      }

      DoStuff(ISOPath, xmlPath, outPath, singleChoice, newTitleID, newGameName, isSilent, deleteISO, ignoreLevel, skipAllDone);
    }

    RiivoDisc disc = new();

    string gameID = "";
    string region = "";
    string maker = "";

    public void DoStuff(string ISOPath, string xmlPath, string outPath, string singleChoice, string newTitleID, string newGameName, bool isSilent, bool deleteISO, int ignoreLevel, bool skipAllDone)
    {
      Random random = new();
      const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
      string randomString = new([.. Enumerable.Repeat(chars, 6).Select(s => s[random.Next(s.Length)])]);
      string extDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
                        $"{Path.GetFileNameWithoutExtension(xmlPath)}-{randomString}"));
      Console.WriteLine($"extDir: {extDir}");
      disc = RiivoDisc.ParseString(xmlPath);
      //string rootPath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(xmlPath)!, "..", ".."));
      string rootPath = Path.GetFullPath(Path.GetDirectoryName(Path.GetDirectoryName(xmlPath))!);

      List<byte> id = [];
      List<byte> name = [];
      using (FileStream iso = new(ISOPath, FileMode.Open))
      {
        string header = "";
        for (int i = 0; i < 4; i++)
        {
          char c = (char)iso.ReadByte();
          header += c;
          if (!((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')))
          {
            Console.WriteLine("ERROR: This isn't a Nintendo Wii ROM File");
            if (ignoreLevel < 2) return;
          }
        }
        if (header == "WBFS")
        {
          iso.Position = 0x200;
          for (int i = 0; i < 8; i++)
          {
            id.Add((byte)iso.ReadByte());
          }

          iso.Position = 0x220;

          while (true)
          {
            byte nameByte = (byte)iso.ReadByte();
            if (nameByte == 0)
            {
              break;
            }
            name.Add(nameByte);
          }
        }
        else
        {
          iso.Position = 0;
          for (int i = 0; i < 8; i++)
          {
            id.Add((byte)iso.ReadByte());
          }

          iso.Position = 0x20;

          while (true)
          {
            byte nameByte = (byte)iso.ReadByte();
            if (nameByte == 0)
            {
              break;
            }
            name.Add(nameByte);
          }
        }
      }

      string titleID = Encoding.UTF8.GetString([.. id], 0, 6);
      string gameName = Encoding.UTF8.GetString([.. name], 0, name.Count);

      gameID = titleID[..3];
      region = titleID.Substring(3, 1);
      maker = titleID.Substring(4, 2);

      Console.WriteLine("TitleID found: " + titleID + "\r\nGame name found: " + gameName + "\r\n");

      if (disc.gameFilter.game != gameID)
      {
        Console.WriteLine("Warning: This riivolution patch only applied to the game that has the TitleID " + disc.gameFilter.game + ".\r\nYours uses the TitleID " + gameID + " and therefore cannot be patched.");
        if (ignoreLevel < 1)
        {
          Console.WriteLine("If you really know what you're doing and want to ignore this, try to run this tool again with the \"--ignore-warnings\" option.");
          return;
        }
      }

      if (disc.gameFilter.regions.Count > 0)
      {
        if (!disc.gameFilter.regions.Contains(region))
        {
          Console.WriteLine("Unsupported region (" + region + ").");
          if (ignoreLevel < 1)
          {
            Console.WriteLine("If you really know what you're doing and want to ignore this, try to run this tool again with the \"--ignore-warnings\" option.");
            return;
          }
        }
      }

      if (newTitleID == "")
      {
        Console.WriteLine("No custom Title ID were specified, therefore your mod will use the same save slot as the game you're modding, which could cause issues with some mods!");
      }

      Console.WriteLine("Extracting ISO...");

      string WITToolPath = GetWITToolPath();
      RunCommand(WITToolPath, "extract -s \"" + ISOPath + "\" -1 -n " + titleID + " . \"" + extDir + "\" --psel=DATA -ovv", isSilent);

      Console.WriteLine("ISO Extracted.");

      List<Patch> patches = [];

      if (!(disc.sections.Count == 1 && disc.sections[0].options.Count == 1 && disc.sections[0].options[0].choices.Count == 1))
      {
        foreach (Section section in disc.sections)
        {
          Console.WriteLine("-Section: \"" + section.name + "\"");
          foreach (Option option in section.options)
          {
            Console.WriteLine("  Option: \"" + option.name + "\"");
            if (option.choices.Count > 1)
            {
              Console.WriteLine("   Choices available:\r\n    0. None");
              List<string> choices = [];
              for (int i = 0; i < option.choices.Count; i++)
              {
                Console.WriteLine("    " + (i + 1) + ". " + option.choices[i].name);
                choices.Add(option.choices[i].name);
              }
              int choosed = -1;
              while (true)
              {
                Console.Write("Please enter the number of the choice you want to use: ");
                try
                {
                  choosed = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception)
                {
                  Console.WriteLine("That's not a number!");
                  continue;
                }

                if (choosed <= choices.Count && choosed >= 0)
                {
                  break;
                }
                else
                {
                  Console.WriteLine("This isn't a valid choice!");
                }
              }
              if (choosed == 0)
              {
                continue;
              }
              foreach (PatchReference patchref in option.choices[choosed - 1].patchReferences)
              {
                int patchToFind = FindPatchIndexByName(patchref.id);
                if (patchToFind < 0)
                {
                  Console.WriteLine("Unable to find patch " + patchref.id);
                  if (ignoreLevel < 1)
                  {
                    Console.WriteLine("If you really know what you're doing and want to ignore this, try to run this tool again with the \"--ignore-warnings\" option.");
                    return;
                  }
                }
                patches.Add(disc.patches[patchToFind]);
              }
            }
            else
            {
              string answer = string.Empty;
              if (singleChoice == "Ask")
              {
                Console.Write("   Only one choice found: " + option.choices[0].name + " - Use it? (Yes/No): ");
                answer = Console.ReadLine() ?? string.Empty;
              }
              else if (singleChoice == "Always")
              {
                answer = "yes";
              }

              if (answer.Equals("yes", StringComparison.InvariantCultureIgnoreCase) || answer.Equals("y", StringComparison.InvariantCultureIgnoreCase))
              {
                foreach (PatchReference patchref in option.choices[0].patchReferences)
                {
                  int patchToFind = FindPatchIndexByName(patchref.id);
                  if (patchToFind < 0)
                  {
                    Console.WriteLine("Unable to find patch " + patchref.id);
                    if (ignoreLevel < 1)
                    {
                      Console.WriteLine("If you really know what you're doing and want to ignore this, try to run this tool again with the \"--ignore-warnings\" option.");
                      return;
                    }
                  }
                  patches.Add(disc.patches[patchToFind]);
                }
              }
            }
          }
        }
      }
      else // No need to ask what to enable and what to disable if there's only one possiblity.
      {
        foreach (PatchReference patchref in disc.sections[0].options[0].choices[0].patchReferences)
        {
          int patchToFind = FindPatchIndexByName(patchref.id);
          if (patchToFind < 0)
          {
            Console.WriteLine("Unable to find patch " + patchref.id);
            if (ignoreLevel < 1)
            {
              Console.WriteLine("If you really know what you're doing and want to ignore this, try to run this tool again with the \"--ignore-warnings\" option.");
              return;
            }
          }
          patches.Add(disc.patches[patchToFind]);
        }
      }

      Dolpatcher dp = new(Path.Combine(extDir, "sys", "main.dol"), isSilent);

      foreach (Patch patch in patches)
      {
        if (patch.root.StartsWith("\\") || patch.root.StartsWith("/"))
          patch.root = patch.root[1..];

        Console.WriteLine("Patching " + patch.id + "...");
        Console.WriteLine("Got " + patch.filePatches.Count + " File Patches.");
        Console.WriteLine("Got " + patch.folderPatches.Count + " Folder Patches.");
        Console.WriteLine("Got " + patch.memoryPatches.Count + " Memory Patches.");

        // File Patches
        foreach (DiscFile filePatch in patch.filePatches)
        {
          DoStringTIDReplacements(ref filePatch.external);

          string filePath = Path.GetFullPath(Path.Combine(rootPath, patch.root, filePatch.external));
          string extPath = Path.GetFullPath(Path.Combine(extDir, "files",
                (filePatch.disc ?? string.Empty).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)));
          Console.WriteLine("Copying " + filePath + " to " + extPath);

          if (string.IsNullOrWhiteSpace(filePatch.disc) || filePatch.create) // Avoid running useless copy commands for files that don't exist AND don't have the "created" flag enabled.
          {
            if (!string.IsNullOrWhiteSpace(filePatch.disc))
            {
              if (!isSilent) Console.WriteLine("Copying " + filePath);
              File.Copy(filePath, extPath, true);
            }
            else if (File.Exists(filePath))
            {
              if (!isSilent) Console.WriteLine("Searching manually for file named " + Path.GetFileName(filePath));
              string foundFile = ProcessDirectory(Path.Combine(extDir, "files"), Path.GetFileName(filePath));
              if (foundFile != "")
              {
                if (!isSilent) Console.WriteLine("Found file " + foundFile);
                File.Copy(filePath, foundFile, true);
              }
              else
              {
                if (!isSilent) Console.WriteLine("Cannot find file " + filePath + " in the disc\r\n");
                continue;
              }
              if (!isSilent) { Console.WriteLine(""); } // Just for good-looking purposes.
              continue;
            }
          }
        }

        // Folder Patches
        foreach (Folder folderPatch in patch.folderPatches)
        {
          DoStringTIDReplacements(ref folderPatch.external);

          string path = Path.GetFullPath(Path.Combine(rootPath, patch.root, folderPatch.external));
          string extPath = Path.GetFullPath(Path.Combine(extDir, "files", (folderPatch.disc == "root") ? string.Empty :
                (folderPatch.disc ?? string.Empty).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)));
          //Console.WriteLine("Copying " + path + " to " + extPath);

          if (folderPatch.create && !Directory.Exists(extPath))
          {
            if (!isSilent) Console.WriteLine("Creating directory " + extPath);
            Directory.CreateDirectory(extPath);
          }

          if (folderPatch.disc == null || folderPatch.disc == "" || Directory.Exists(extPath)) // Avoid running useless copy commands for folders that doesn't exist AND don't have the "created" flag enabled (this is used for region-specific folders in NewerSMBW, for example)
          {
            if (folderPatch.disc != "" && folderPatch.disc != null)
            {
              if (!isSilent) Console.WriteLine("Copying " + path + " to " + extPath);
              CopyDirectoryRecursive(path, extPath, folderPatch.recursive, isSilent);
            }
            else if (Directory.Exists(path))
            {
              if (!isSilent) Console.WriteLine("Searching manually for files contained in " + path);
              foreach (string fileName in Directory.GetFiles(path))
              {
                if (!isSilent) Console.WriteLine("Searching for " + fileName);
                string foundFile = ProcessDirectory(Path.Combine(extDir, "files"), Path.GetFileName(fileName));
                if (foundFile != "")
                {
                  if (!isSilent) Console.WriteLine("Found file " + foundFile);
                  File.Copy(fileName, foundFile, true);

                }
                else
                {
                  if (!isSilent) Console.WriteLine("Cannot find file " + fileName + " in the disc\r\n");
                  continue;
                }
              }
              if (!isSilent) Console.WriteLine(""); // Just for good-looking purposes.
              continue;
            }
          }
        }

        foreach (Memory memoryPatch in patch.memoryPatches)
        {
          if (memoryPatch.valueFile == "")
          {
            if (!isSilent) Console.WriteLine("Trying to patch " + memoryPatch.value.AsString() + " at 0x" + memoryPatch.offset.ToString("X8") + "...");

            bool success = dp.DoMemoryPatch(memoryPatch.offset, [.. memoryPatch.value], [.. memoryPatch.original]);

            if (!isSilent && success) Console.WriteLine("Success.\r\n");
            else if (!isSilent && !success) Console.WriteLine("Couldn't apply this patch (This isn't necessarely an error, this is usually meant for different regions support).\r\n");
          }
          else
          {
            DoStringTIDReplacements(ref memoryPatch.valueFile);
            string memFilePath = Path.Combine(rootPath, patch.root, memoryPatch.valueFile);
            if (File.Exists(memFilePath))
            {
              if (!isSilent) Console.WriteLine("Binary file " + memoryPatch.valueFile + " found, patching...");

              bool success = dp.DoMemoryPatch(memoryPatch.offset, File.ReadAllBytes(memFilePath), [.. memoryPatch.original]);

              if (!isSilent && success) Console.WriteLine("Binary file " + memoryPatch.valueFile + " patched successfully.\r\n");
              else if (!isSilent && !success) Console.WriteLine("Binary file " + memoryPatch.valueFile + " coudln't be patched.\r\n");
            }
          }
        }
      }

      if (!skipAllDone)
      {
        try
        {
          if (disc.hasSaveGamePatches)
          {
            Application.Instance.Invoke(() =>
            {
              MessageBox.Show("WARNING: This mod uses savegame patches, which can't be integrated into an ISO/WBFS.\r\n" +
                  "This isn't a problem for most mods, but by default the same save slot as the game you're modding will be used for the mod you're trying to build.\r\n" +
                  "THIS PROBLEM CAN BE AVOIDED BY CHANGING THE TITLEID OF YOUR MOD, SEE HELP PAGE (-h or --help) FOR MORE INFO\r\n\r\n" +
                  "However, some mods use this kind of patch to have the default save file changed."/*" If this is your case, ask for support on discord at Asu-chan#2929"*/, "Memory Patches Warning", MessageBoxButtons.OK, MessageBoxType.Warning);
            });
          }

          if (disc.badMemPatches)
          {
            Application.Instance.Invoke(() =>
            {
              MessageBox.Show("WARNING: Due to some memory patches being applied under 0x80004000, your game may not work on USB Loaders.\r\n\r\n" +
                  "This does NOT necessarely mean that any error occured; If you play your patched rom on Dolphin Emulator you should be fine.\r\n\r\n" +
                  "A fix for this is planned, but it's no easy task so don't expect it to see the light of the day too quickly.\r\n\r\n" +
                  "If you can, ask your mod's maker to put their code hacks in a different place.", "Memory Patches Warning", MessageBoxButtons.OK, MessageBoxType.Warning);
            });
          }
        }
        catch (Exception)
        {
          if (disc.hasSaveGamePatches)
          {
            Console.WriteLine("WARNING: This mod uses savegame patches, which can't be integrated into an ISO/WBFS.\r\n" +
                "This isn't a problem for most mods, but by default the same save slot as the game you're modding will be used for the mod you're trying to build.\r\n" +
                "THIS PROBLEM CAN BE AVOIDED BY CHANGING THE TITLEID OF YOUR MOD, SEE HELP PAGE (-h or --help) FOR MORE INFO\r\n\r\n" +
                "However, some mods use this kind of patch to have the default save file changed.");
          }

          if (disc.badMemPatches)
          {
            Console.WriteLine("WARNING: Due to some memory patches being applied under 0x80004000, your game may not work on USB Loaders.\r\n\r\n" +
                "This does NOT necessarely mean that any error occured; If you play your patched rom on Dolphin Emulator you should be fine.\r\n\r\n" +
                "A fix for this is planned, but it's no easy task so don't expect it to see the light of the day too quickly.\r\n\r\n" +
                "If you can, ask your mod's maker to put their code hacks in a different place.");
          }
        }
      }

      dp.SaveDol();

      Console.WriteLine("Done patching, rebuilding...");

      if (newTitleID != "")
      {
        string oldtid = titleID;
        char[] oldttid = titleID.ToCharArray();
        char[] newttid = newTitleID.ToCharArray();
        for (int i = 0; i < 6; i++)
        {
          if (newttid[i] == '.')
          {
            continue;
          }
          oldttid[i] = newttid[i];
        }
        titleID = new string(oldttid);
        gameID = titleID[..3];
        Console.WriteLine("Changing TitleID from " + oldtid + " to " + newTitleID + " -> " + titleID);
      }

      if (newGameName != "")
      {
        Console.WriteLine("Changing game name from " + gameName + " to " + newGameName);
        gameName = newGameName;
      }
      else
      {
        gameName += " [MODDED]";
      }

      Console.WriteLine("");

      RunCommand(WITToolPath, "copy \"" + extDir + "\" \"" + outPath + "\" -ovv --disc-id=" + titleID + " --tt-id=" + gameID + " --name \"" + gameName + "\"", isSilent);

      if (deleteISO)
      {
        if (!isSilent) { Console.WriteLine("Removing extracted patched rom directory..."); }
        Directory.Delete(extDir, recursive: true);
        if (!isSilent) { Console.WriteLine("Removed sucessfully"); }
      }

      Console.WriteLine("All done!");

      if (!skipAllDone) Console.ReadLine();
    }

    // This part is from https://docs.microsoft.com/en-us/dotnet/api/system.io.directory.getfiles?view=net-5.0
    public static string ProcessDirectory(string targetDirectory, string wantedFile)
    {
      string[] fileEntries = Directory.GetFiles(targetDirectory);
      foreach (string fileName in fileEntries)
      {
        string maybeFound = ProcessFile(fileName, wantedFile);
        if (maybeFound != "")
        {
          return maybeFound;
        }
      }

      string[] subdirectoryEntries = Directory.GetDirectories(targetDirectory);
      foreach (string subdirectory in subdirectoryEntries)
      {
        string maybeFound = ProcessDirectory(subdirectory, wantedFile);
        if (maybeFound != "")
        {
          return maybeFound;
        }
      }

      return "";
    }
    public static string ProcessFile(string path, string wantedFile)
    {
      string filename = Path.GetFileName(path);
      if (filename.Equals(wantedFile, StringComparison.OrdinalIgnoreCase))
      {
        return path;
      }
      return "";
    }

    public void DoStringTIDReplacements(ref string str)
    {
      if (str.Contains("{$__region}"))
        str = str.Replace("{$__region}", region);
      if (str.Contains("{$__gameid}"))
        str = str.Replace("{$__gameid}", gameID);
      if (str.Contains("{$__maker}"))
        str = str.Replace("{$__maker}", maker);
    }

    public int FindPatchIndexByName(string name)
    {
      for (int i = 0; i < disc.patches.Count; i++)
      {
        if (disc.patches[i].id == name)
        {
          return i;
        }
      }

      return -1;
    }

    public void RunCommand(string executable, string arguments, bool isSilent)
    {
      System.Diagnostics.Process command = new();
      command.StartInfo.FileName = executable;
      command.StartInfo.Arguments = arguments;
      command.StartInfo.UseShellExecute = false;
      command.StartInfo.RedirectStandardOutput = true;
      command.StartInfo.WorkingDirectory = AppContext.BaseDirectory;
      command.Start();
      while (!command.StandardOutput.EndOfStream && !isSilent)
      {
        Console.WriteLine(command.StandardOutput.ReadLine());
      }
      command.WaitForExit();
    }

    public string GetWITToolPath()
    {

      string toolName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
        ? "wit.exe"
        : "wit";

      string toolPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "tools", toolName));

      if (!File.Exists(toolPath))
        throw new FileNotFoundException($"The required external tool {toolName} was not found in the tools subdirectory");

      return toolPath;
    }

    static void CopyDirectoryRecursive(string source, string destination, bool recursive, bool isSilent)
    {
      Directory.CreateDirectory(destination);

      var searchOption = recursive
          ? SearchOption.AllDirectories
          : SearchOption.TopDirectoryOnly;

      if (recursive)
      {
        foreach (string directory in Directory.GetDirectories(
                     source, "*", SearchOption.AllDirectories))
        {
          string relativePath = Path.GetRelativePath(source, directory);
          Directory.CreateDirectory(Path.Combine(destination, relativePath));
        }
      }

      foreach (string file in Directory.GetFiles(source, "*", searchOption))
      {
        string relativePath = Path.GetRelativePath(source, file);
        string destinationFile = Path.Combine(destination, relativePath);

        Directory.CreateDirectory(Path.GetDirectoryName(destinationFile)!);
        File.Copy(file, destinationFile, overwrite: true);
        if (!isSilent) Console.WriteLine("Writing file " + file + " in " + destinationFile);
      }
    }
  }
}
