using AssimilationSoftware.Maroon.Model;
using AssimilationSoftware.TodoSort.Core.Search;
using CommandLine;

namespace AssimilationSoftware.TodoSort.CLI.Options
{
    [Verb("bump-list", HelpText = "Runs the bump command over a list of search terms from a file (format: title,type)")]
    public class BumpListOptions : UniversalOptions
    {
        [Option('f', "filename", HelpText = "File name containing the list of items to bump", Required = true)]
        public string FileName { get; set; }

        [Option('o', "outfile", HelpText = "The file to write failed search entries to. Write to console if unspecified.")]
        public string? OutFileName { get; set; }
    }
}
