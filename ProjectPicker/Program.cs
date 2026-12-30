/* Notes
 *  Could make the random picker and editing separate classes to simplify this file
 *  Could add notes to a project at some point instead of having to write comments here
 *      Maybe use like csv or something IDK
 *  Weight random options based off of how many times they've been worked on
 */

using System.Text.RegularExpressions;
using ProjectPicker;

string projectFolder = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
Directory.SetCurrentDirectory(projectFolder);

const string PROJECT_DIRECTORY = "Saves";
const string PROJECTS_FILE_PATH = $"{PROJECT_DIRECTORY}/projects_test.txt";

List<string> projects = FileHandling.TryReadAllLines(PROJECTS_FILE_PATH);;

try
{
    projects = FileHandling.TryReadAllLines(PROJECTS_FILE_PATH);
}
catch
{
    Console.WriteLine("Could not access prior saves or create a new save. Exiting...");
    Exit();
}
var rng = new Random();

Options? selectedOption = null;

do
{
    string[] optionNames = Enum.GetNames<Options>();
    for(int i = 0; i < optionNames.Length; i++)
    {
        Console.WriteLine($"{i}. {ParsePascalCase(optionNames[i])}");
    }
    Console.Write("Choose a function: ");
    string response = Console.ReadLine() ?? "";
    
    try
    {
        selectedOption = (Options)(Convert.ToInt32(response) + 1);
    }
    catch
    {
        // TODO allow typing in name of activity instead of number
        Console.WriteLine("Nuh uh");
        continue;
    }

    switch (selectedOption)
    {
        case Options.ChooseProject:
            ChooseProject();
            break;
        case Options.EditProjects:
            EditProjects();
            break;
        case Options.ViewAllProjects:
            ViewAllProjects();
            break;
        case Options.Exit:
            Console.WriteLine("\nExiting...");
            continue;
        default:
            Console.WriteLine();
            Console.WriteLine("Please enter a number between 1 and " + (Enum.GetNames<Options>().Length - 1));
            continue;
    }

    Console.WriteLine();

} while (selectedOption != Options.Exit);

Exit();

string ParsePascalCase(string pascalCase)
{
    return Regex.Replace(pascalCase, "(\\B[A-Z])", " $1");
}

void ChooseProject()
{
    Console.WriteLine("\nChoosing random project...");
    if (projects.Count > 0)
    {
        string pickedProject = PickRandomProject();
        Console.WriteLine(pickedProject);
    }
    else
    {
        AddProject();
        File.WriteAllLines(PROJECTS_FILE_PATH, projects);
    }
}

string PickRandomProject()
{
    return projects[rng.Next(0, projects.Count)];
}

void ViewAllProjects(bool orderedList = false)
{
    Console.WriteLine();
    
    if (orderedList)
    {
        Console.WriteLine("0. Back\n");
    }
    
    for (int i = 0; i < projects.Count; i++)
    {
        string beginning = orderedList ? $"{i + 1}." : "-";
        Console.WriteLine($"{beginning} {projects[i]}");
    }
}

void EditProjects()
{
    Console.WriteLine("\nLoading editor...");

    int editOption;
    do
    {
        Console.WriteLine("\n0. Back");
        Console.WriteLine("1. Add New Project");
        Console.WriteLine("2. Edit Project");
        Console.WriteLine("3. Delete Project");
        Console.WriteLine("4. View All Projects");
        Console.Write("\nChoose an option: ");
        string response = Console.ReadLine() ?? "";

        try
        {
            editOption = Convert.ToInt32(response);
        }
        catch
        {
            // TODO allow typing in name of activity instead of number
            Console.WriteLine("Nuh uh");
            return;
        }

        switch (editOption)
        {
            case 0:
                break;
            case 1:
                AddProject();
                break;
            case 2:
                EditProject();
                break;
            case 3:
                DeleteProject();
                break;
            case 4:
                ViewAllProjects();
                break;
            default:
                Console.WriteLine();
                Console.WriteLine("Please enter a number between 1 and 3.");
                break;
        }
        
        File.WriteAllLines(PROJECTS_FILE_PATH, projects);
    } while (editOption != 0);
    
}

void AddProject()
{
    Console.WriteLine("\nCreate a New Project.");
    Console.WriteLine("Enter 0 to Go Back.\n");
    Console.Write("Project Name: ");
    // TODO make so it can't be null
    string projectName = Console.ReadLine() ?? "";

    if (projectName == "0")
    {
        return;
    }
    
    if (projectName != "")
    {
        projects.Add(projectName);
    }
}

void EditProject()
{
    int projectIndex = -1;
    do
    {
        ViewAllProjects(true);

        Console.Write("Project Index: ");
        // TODO make so it can't be null
        string response = Console.ReadLine() ?? "";
        int responseNumber = 0;
        
        try
        {
            responseNumber = Convert.ToInt32(response);
        }
        catch
        {
            Console.WriteLine("");
        }

        if (responseNumber > 0 && responseNumber <= projects.Count)
        {
            projectIndex = responseNumber - 1;
        } 
        else if (responseNumber == 0)
        {
            return;
        }
        
    } while (projectIndex == -1);
    
    Console.WriteLine($"\n{projects[projectIndex]}");
    // TODO make so that the project name is put after the colon and the text can be edited directly
    Console.Write("New Name: ");
    string newName = Console.ReadLine() ?? "";

    if (newName != "")
    {
        projects[projectIndex] = newName;
    }

}

void DeleteProject()
{
    int projectIndex = -1;
    do
    {
        ViewAllProjects(true);

        Console.Write("Project Index: ");
        // TODO make so it can't be null
        string response = Console.ReadLine() ?? "";
        int responseNumber = 0;
        
        try
        {
            responseNumber = Convert.ToInt32(response);
        }
        catch
        {
            Console.WriteLine("");
        }

        if (responseNumber > 0 && responseNumber <= projects.Count)
        {
            projectIndex = responseNumber - 1;
        }
        else if (responseNumber == 0)
        {
            return;
        }
        
    } while (projectIndex == -1);

    projects.RemoveAt(projectIndex);
}

void Exit()
{
    Console.WriteLine("Done!");
    Environment.Exit(1);
}

enum Options
{
    Exit,
    ChooseProject,
    EditProjects,
    ViewAllProjects
}