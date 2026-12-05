using UnityEngine.SceneManagement;


public sealed class SceneCommand : IConsoleCommand
{
    public string Name => "scene";
    public string Usage => "scene [<name|index>]";
    public string Description => "Loads a scene by name or index. " +
        "Leave blank for current.";

    public string Execute(string[] args, ConsoleContext context)
    {
        // "load next" alias in the future?
        int current = SceneManager.GetActiveScene().buildIndex;

        if (args.Length == 0)
        {
            SceneManager.LoadScene(current);
            return null;
        }

        if (args.Length != 1)
        {
            context.PrintError(Usage);
            return null;
        }

        if (int.TryParse(args[0], out int index))
        {
            SceneManager.LoadScene(index);
            return null;
        }

        SceneManager.LoadScene(args[0]);
        return null;
    }
}
