var rootPath = args[0];
var rootDirectory = new DirectoryInfo(rootPath);

var badStrings = new[] { "free", "uploaded", "upload", "www.", ".com", ".net" };

if (!rootDirectory.Exists)
{
    Console.WriteLine($"The directory {rootPath} does not exist.");
    return;
}

var musicFiles = rootDirectory.GetFiles("*.mp3", SearchOption.AllDirectories);

foreach (var file in musicFiles)
{
    using var tagLibFile = TagLib.File.Create(file.FullName);

    var albumArtists =
        tagLibFile.Tag.AlbumArtists.SelectMany(SplitNames).ToArray();

    var performers =
        tagLibFile.Tag.Performers.SelectMany(SplitNames).ToArray();

    var composers =
        tagLibFile.Tag.Composers.SelectMany(SplitNames).ToArray();

    if (tagLibFile.Tag.AlbumArtists.Any(n => n.Contains("Music:")))
    {
        composers = composers.Concat(albumArtists).ToArray();
    }

    if (performers.Count() == 1
            && performers[0] != "Various Artists"
            && albumArtists.Count() == 1
            && albumArtists[0] == "Various Artists"
    )
    {
        tagLibFile.Tag.AlbumArtists = performers;
    }
    else
    {
        tagLibFile.Tag.AlbumArtists = albumArtists;
    }

    tagLibFile.Tag.Performers = performers;
    tagLibFile.Tag.Composers = composers;

    if (badStrings.Any(s => tagLibFile.Tag.Description.Contains(s, StringComparison.OrdinalIgnoreCase)))
    {
        tagLibFile.Tag.Description = "";
    }

    if (badStrings.Any(s => tagLibFile.Tag.Comment.Contains(s, StringComparison.OrdinalIgnoreCase)))
    {
        tagLibFile.Tag.Comment = "";
    }

    Console.WriteLine(file.FullName);
    Console.WriteLine(string.Join("; ", albumArtists));
    Console.WriteLine(string.Join("; ", performers));
    Console.WriteLine();
    // tagLibFile.Save();
}

static string[] SplitNames(string name) => name
    // spit names
    .Split(',')
    .SelectMany(n => n.Split('&'))
    .SelectMany(n => n.Split("and"))
    .SelectMany(n => n.Split("And"))
    .SelectMany(n => n.Split("AND"))

    // normalize names
    .Select(n => n.Replace("AC-DC", "AC/DC"))
    .Select(n => n.Replace("A.R.", "A. R."))
    .Select(n => n.Replace("K.K.", "KK"))
    .Select(n => n.Replace("K. K.", "KK"))
    .Select(n => n.Replace("Shankar Ehsaan Loy", "Shankar-Ehsaan-Loy"))
    .Select(n => n.Replace("Jatin Lalit", "Jatin-Lalit"))
    .Select(n => n.Replace("Jatin - Lalit", "Jatin-Lalit"))
    .Select(n => n.Replace("Nadeem Shravan", "Nadeem-Shravan"))
    .Select(n => n.Replace("Nadeem - Shravan", "Nadeem-Shravan"))
    .Select(n => n.Replace("A.K.", "A. K."))
    .Select(n => n.Replace("'s Songs", ""))
    .Select(n => n.Replace("Music: ", ""))
    .Select(n => n.Replace("Lyrics: ", ""))

    // cleanup
    .Select(n => n.Trim())
    .Where(n => !string.IsNullOrEmpty(n))
    .Select(n => n is "Various" ? "Various Artists" : n)
    .Distinct()
    .ToArray();

public record Config(string RootPath, bool Save = false);