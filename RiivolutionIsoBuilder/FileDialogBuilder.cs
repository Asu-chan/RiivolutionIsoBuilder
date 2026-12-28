using Eto.Forms;

public static class FileDialogBuilder
{

  public enum FileDialogType
  {
    OPEN_FILE,
    SAVE_FILE
  }

  public static string? FileDialogManager(FileDialogType type, string title, FileFilter[] filters)
  {
    try
    {
      FileDialog dialog;

      // First determine the dialog type
      if (type == FileDialogType.OPEN_FILE)
        dialog = new OpenFileDialog();
      else
        dialog = new SaveFileDialog();

      // Then set its properties
      dialog.Title = title;
      foreach (FileFilter filter in filters)
        dialog.Filters.Add(filter);

      // Display dialog and return the filename if the result is ok
      if (dialog.ShowDialog(null) == DialogResult.Ok)
        return ResolvePath(dialog.FileName, type);

      return null;
    }
    catch (PlatformNotSupportedException ex)
    {
      // This catches the specific error that the GUI toolkit throws 
      // when it detects it's running on an environment it can't initialize.
      Console.WriteLine($"[Warning] GUI dialog failed: {ex.Message}. Falling back to console input.");
    }
    catch (Exception ex)
    {
      // Catch any other library initialization failure
      Console.WriteLine($"[Warning] GUI dialog failed due to library issue: {ex.Message}. Falling back to console input.");
    }

    Console.Write("Please enter the file path here : ");
    string? consoleInput = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(consoleInput))
    {
      return ResolvePath(consoleInput, type);
    }
    else
    {
      Console.WriteLine("Failed to get file path. Operation aborted.");
      return null;
    }
  }

  private static string? ResolvePath(string rawPath, FileDialogType dialogType)
  {
    string fullpath = Path.GetFullPath(rawPath.Trim());

    if (dialogType == FileDialogType.OPEN_FILE && !File.Exists(fullpath))
    {
      Console.WriteLine("Specified file does not exist. Operation aborted.");
      return null;
    }

    return fullpath;
  }
}
