
public class Test
{
    static void Main(string[] args)
    {
        ///List to Test
        List<string> imageurlList = new()
         { "http://imgur.com/a/cjh4E", "http://imgur.com/gallery/59npG", "http://imgur.com/OzZUNMM", "http://i.imgur.com/altd8Ld.png" };


        /// Console write all info required.
        foreach (string link in imageurlList)
        {
            // Take advantage of this to sparse url properly
            UriBuilder uri = new(link);
           
            var dataImg = GetImageInfo(uri.Path);
            Console.WriteLine(dataImg);

        }

    }
    /// <summary>
    /// Image Parser; finds out id and type from the url parameter
    /// </summary>
    /// <param name="url"></param>
    /// <returns></returns>
    static ImageInfo GetImageInfo(string url)
    {

        string id, type;

        ///  this determines if album or gallery if not switch will default to image
        type = url.Contains("/a/") ? "album" : url.Contains("/gallery/") ? "gallery" : "image";

        Console.WriteLine(type);
        switch (type)
        {
            case "album":

                id = url.Remove(0, 3);

                break;
            case "gallery":
                id = url.Remove(0, 9);
                break;
            default:
                // need to find something to handle and remove extention names a bit more elquently 
                // not in love with this part.
                id = Path.GetFileNameWithoutExtension(url.Remove(0,1));
                break;

        }

        return new ImageInfo(id, type);

    }

}

/// <summary>
///  DTO for ImageInfo contains all members ID and Type
/// </summary>
public class ImageInfo
{
    public string Id { get; }
    public string Type { get; }

    public ImageInfo(string id, string type)
    {
        Id = id;
        Type = type;

    }

    public override string ToString()
    {
        // return to Console as  { id: "cjh4E", type: "album" }

        return $"id: '{Id}', type: '{Type}'";
    }

}




/// <summary>
/// this holds info to return
/// </summary>



// //     public static string } xur last C# code is saved below:
// // // // Your last Plain Text code is saved below:
// // // // I, [Jason Salguero], attest that I am the person applying for this position and 
// // // // completing this interview. 
// // // // I confirm that I am answering all questions independently, without any outside assistance.



// // // // Imgur is a popular website for storing digital images

// // // // Create a function that takes an imgur link (as a string) and extracts the unique id and type.
// // // // Return an object containing the unique id, and a string indicating what type of link it is.

// // // // The link could be pointing to:

// // // // An album (e.g. http://imgur.com/a/cjh4E)
// // // // A gallery (e.g. http://imgur.com/gallery/59npG)
// // // // An image (e.g. http://imgur.com/OzZUNMM)
// // // // An image (direct link) (e.g. http://i.imgur.com/altd8Ld.png)

// // // // Examples
// // // // imgurParser("http://imgur.com/a/cjh4E") ➞ { id: "cjh4E", type: "album" }

// // // // imgurParser("http://imgur.com/gallery/59npG") ➞ { id: "59npG", type: "gallery" }

// // // // imgurParser("http://imgur.com/OzZUNMM") ➞ { id: "OzZUNMM", type: "image" }

// // // // imgurParser("http://i.imgur.com/altd8Ld.png") ➞ { id: "altd8Ld", type: "image" }

