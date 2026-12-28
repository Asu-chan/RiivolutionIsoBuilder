using Eto.Forms;

public static class FileDialogBuilder
{
  public enum FileDialogType
  {
    OPEN_FILE,
    SAVE_FILE
  }

  public static string? FileDialogManager(
      FileDialogType type,
      string title,
      FileFilter[] filters)
  {
    try
    {
      // Execute all GUI operations on the Eto UI thread.
      string? fileName = Application.Instance.Invoke(() =>
      {
        using FileDialog dialog = type == FileDialogType.OPEN_FILE
                  ? new OpenFileDialog()
                  : new SaveFileDialog();

        dialog.Title = title;

        foreach (FileFilter filter in filters)
          dialog.Filters.Add(filter);

        // Blocks until the user selects OK or Cancel.
        if (dialog.ShowDialog(null) == DialogResult.Ok)
          return dialog.FileName;

        return null;
      });

      // Cancel is not an error and should not trigger console fallback.
      if (fileName == null)
        return null;

      return ResolvePath(fileName, type);
    }
    catch (PlatformNotSupportedException ex)
    {
      Console.WriteLine(
          $"[Warning] GUI dialog failed: {ex.Message}. Falling back to console input.");
    }
    catch (Exception ex)
    {
      Console.WriteLine(
          $"[Warning] GUI dialog failed due to library issue: {ex}. Falling back to console input.");
    }

    // Console fallback if the GUI is unavailable.
    Console.Write("Please enter the file path here: ");
    string? consoleInput = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(consoleInput))
      return ResolvePath(consoleInput, type);

    Console.WriteLine("Failed to get file path. Operation aborted.");
    return null;
  }

  private static string? ResolvePath(
      string rawPath,
      FileDialogType dialogType)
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
