using Microsoft.AspNetCore.Hosting;
using System.IO;

public interface IPathProvider
{
    string MapPath(string path);
    string RootPath(string path);
}

public class PathProvider : IPathProvider
{
    private IWebHostEnvironment _hostingEnvironment;

    public PathProvider(IWebHostEnvironment environment)
    {
        _hostingEnvironment = environment;
    }

    public string MapPath(string path)
    {
        var filePath = Path.Combine(_hostingEnvironment.WebRootPath, path);
        return filePath;

        //_hostingEnvironment.ContentRootPath
    }


    public string RootPath(string path)
    {
        var filePath = string.Concat(_hostingEnvironment.ContentRootPath, path);
        return filePath;

        //_hostingEnvironment.ContentRootPath
    }


}