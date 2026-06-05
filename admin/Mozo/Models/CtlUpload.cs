using Microsoft.AspNetCore.Html;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;

[Serializable()]
public class CtlUpload
{

    //c.GetFieldJson("FormatoAceptado", "Multiple", "FlPrefijo",  "CoTipoArchivo", "CoSendTo", "FuncionFinProceso", "FlPreview");
    //  [JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }

    //[JsonPropertyName("NoImageName")] public string NoImageName { get; set; }

    //[JsonPropertyName("TxUrl")] public string TxUrl { get; set; }

    //[JsonPropertyName("Model")] public object Model { get; set; }

    [JsonPropertyName("CoSendTo")] public int? CoSendTo { get; set; }
    [JsonPropertyName("TipoArchivo")] public TipoSeleccionModel TipoArchivo { get; set; }

    [JsonPropertyName("TxPrefij")] public string TxPrefij { get; set; }

    [JsonPropertyName("Data")] public HtmlString Data { get; set; }
    [JsonPropertyName("TxImageName")] public string TxImageName { get; set; }

    [JsonPropertyName("Id")] public string Id { get; set; }

    [JsonPropertyName("FlPreview")] public int? FlPreview { get; set; }
    [JsonPropertyName("FlRequired")] public int? FlRequired { get; set; }
    [JsonPropertyName("FlMultiple")] public int? FlMultiple { get; set; }
    [JsonPropertyName("TxEndProcessFunction")] public string TxEndProcessFunction { get; set; }

    //[JsonPropertyName("MaxFileSizeMB")] public int? MaxFileSizeMB { get; set; }
    //[JsonPropertyName("FileParts")] public List<String> FileParts { get; set; }
    [JsonPropertyName("baseFileName")] public string baseFileName { get; set; }

    [JsonPropertyName("TxTitle")] public string TxTitle { get; set; }

    //[JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

    //[JsonPropertyName("ArchivoCol")] public List<ArchivoModel> ArchivoCol { get; set; }

    [JsonPropertyName("TxAcceptedFormat")] public string TxAcceptedFormat { get; set; }

    public HtmlString GetAcceptedFormat()
    {
        StringBuilder sb = new StringBuilder("");
        if (TxAcceptedFormat.NoNulo())
        {
            string[] ss = TxAcceptedFormat.Split(char.Parse("|"));
            foreach (string s in ss)
            {
                sb.Append(string.Concat(".", s.Minuscula(), ","));
            }
            return new HtmlString(string.Concat("accept='", sb.ToString(), "'"));
        }
        return new HtmlString("");
    }

    public HtmlString GetMultiple()
    {
        return FlMultiple.Equals(1) ? new HtmlString("multiple") : new HtmlString("");
    }

    public HtmlString GetRequired()
    {
        return FlRequired.Equals(1) ? new HtmlString("required='required'") : new HtmlString("");
    }

    //[DataMember(EmitDefaultValue = false, Name = "FileName")] public string FileName { get; set; }

    //[DataMember(EmitDefaultValue = false, Name = "TempFolder")] public string TempFolder { get; set; }



    private string NumeroRandom()
    {

        Random rnd = new Random();

        int PrefixId = 1;

        EnuCommon.RandomListUnica.Add(PrefixId);

        while (EnuCommon.RandomListUnica.Contains(PrefixId))
        {
            PrefixId = rnd.Next(15239);
            if (!EnuCommon.RandomListUnica.Contains(PrefixId))
            {
                EnuCommon.RandomListUnica.Add(PrefixId);
                break;
            }

        }
        return PrefixId.Text();

    }

    public CtlUpload()
    {
        //FileParts = new List<string>();
        TxPrefij = "CtlUpload";
        TxTitle = "Selecciona";
        //FlPrefijo = 0;
        CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal;
        //ArchivoCol = new List<ArchivoModel>();
        //Archivo = new ArchivoModel();
        Id = NumeroRandom();


    
    }

    /// <summary>
    /// original name + ".part_N.X" (N = file part number, X = total files)
    /// Objective = enumerate files in folder, look for all matching parts of split file. If found, merge and return true.
    /// </summary>
    /// <param name="FileName"></param>
    /// <returns></returns>
    
    //public bool MergeFile(string FileName)
    //{
    //    bool rslt = false;
    //    // parse out the different tokens from the filename according to the convention
    //    string partToken = ".part_";
    //    baseFileName = FileName.Substring(0, FileName.IndexOf(partToken));
    //    string trailingTokens = FileName.Substring(FileName.IndexOf(partToken) + partToken.Length);
    //    int FileIndex = 0;
    //    int FileCount = 0;
    //    int.TryParse(trailingTokens.Substring(0, trailingTokens.IndexOf(".")), out FileIndex);
    //    int.TryParse(trailingTokens.Substring(trailingTokens.IndexOf(".") + 1), out FileCount);
    //    // get a list of all file parts in the temp folder
    //    string Searchpattern = Path.GetFileName(baseFileName) + partToken + "*";
    //    string[] Files = Directory.GetFiles(Path.GetDirectoryName(FileName), Searchpattern);
    //    //string[] FilesList = Directory.GetFiles(Path.GetDirectoryName(FileName), Searchpattern);
    //    //MergeFileManager.Instance.AddFile(FileName);


    //    //string[] FilesListToDelete = FilesList;
    //    //  merge .. improvement would be to confirm individual parts are there / correctly in sequence, a security check would also be important
    //    // only proceed if we have received all the file chunks
    //    if (Files.Count() == FileCount)
    //    {
    //        // use a singleton to stop overlapping processes
    //        if (!MergeFileManager.Instance.InUse(baseFileName))
    //        {

    //            MergeFileManager.Instance.AddFile(baseFileName);

    //            if (File.Exists(baseFileName))
    //            {
    //                //if (IsFileinUse(new FileInfo(baseFileName)))
    //                // {
    //                File.Delete(baseFileName);
    //                // }
    //            }

    //            // add each file located to a list so we can get them into 
    //            // the correct order for rebuilding the file

    //            List<SortedFile> MergeList = new List<SortedFile>();
    //            foreach (string File in Files)
    //            {
    //                SortedFile sFile = new SortedFile();
    //                sFile.FileName = File;
    //                baseFileName = File.Substring(0, File.IndexOf(partToken));
    //                trailingTokens = File.Substring(File.IndexOf(partToken) + partToken.Length);
    //                int.TryParse(trailingTokens.Substring(0, trailingTokens.IndexOf(".")), out FileIndex);
    //                sFile.FileOrder = FileIndex;
    //                MergeList.Add(sFile);
    //            }
    //            // sort by the file-part number to ensure we merge back in the correct order
    //            var MergeOrder = MergeList.OrderBy(s => s.FileOrder).ToList();
    //            using (FileStream FS = new FileStream(baseFileName, FileMode.Create))
    //            {
    //                // merge each file chunk back into one contiguous file stream
    //                foreach (SortedFile chunk in MergeOrder)
    //                {
    //                    try
    //                    {
    //                        using (FileStream fileChunk = new FileStream(chunk.FileName, FileMode.Open))
    //                        {
    //                            fileChunk.CopyTo(FS);
    //                            fileChunk.Dispose();
    //                        }
    //                        // Delete chunks or parts of transfered file
    //                        GC.Collect();
    //                        GC.WaitForPendingFinalizers();
    //                        File.SetAttributes(chunk.FileName, FileAttributes.Normal);
    //                        File.Delete(chunk.FileName);
    //                    }
    //                    catch (IOException ex)
    //                    {
    //                        throw ex;
    //                        //File.AppendAllText(
    //                        //    Path.GetDirectoryName(baseFileName) + @"\Errorlog.txt", ex.Message + Environment.NewLine);
    //                    }
    //                }
    //            }
    //            rslt = true;

    //            //// unlock the file from singleton
    //            MergeFileManager.Instance.RemoveFile(baseFileName);
    //        }

    //    }
    //    return rslt;
    //}

    //protected virtual bool IsFileinUse(FileInfo file)
    //{
    //    FileStream stream = null;

    //    try
    //    {
    //        stream = file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
    //    }
    //    catch (IOException)
    //    {
    //        //the file is unavailable because it is:
    //        //still being written to
    //        //or being processed by another thread
    //        //or does not exist (has already been processed)
    //        return true;
    //    }
    //    finally
    //    {
    //        if (stream != null)
    //            stream.Close();
    //    }
    //    return false;
    //}


}

//public struct SortedFile
//{
//    public int FileOrder { get; set; }
//    public string FileName { get; set; }
//}

//public class MergeFileManager
//{
//    private static MergeFileManager instance;
//    private List<string> MergeFileList;

//    private MergeFileManager()
//    {
//        try
//        {
//            MergeFileList = new List<string>();
//        }
//        catch { }
//    }

//    public static MergeFileManager Instance
//    {
//        get
//        {
//            if (instance == null)
//                instance = new MergeFileManager();
//            return instance;
//        }
//    }

//    public void AddFile(string BaseFileName)
//    {
//        MergeFileList.Add(BaseFileName);
//    }

//    public bool InUse(string BaseFileName)
//    {
//        //FileStream stream = null;

//        //try
//        //{
//        //    stream = System.IO.File.Open(BaseFileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
//        //}
//        //catch (IOException ex)
//        //{
//        //    //the file is unavailable because it is:
//        //    //still being written to
//        //    //or being processed by another thread
//        //    //or does not exist (has already been processed)
//        //    return true;
//        //}
//        //finally
//        //{
//        //    if (stream != null)
//        //        stream.Close();
//        //}
//        //return false;


//        return MergeFileList.Contains(BaseFileName);
//    }

//    public bool RemoveFile(string BaseFileName)
//    {
//        return MergeFileList.Remove(BaseFileName);
//    }

//    public int Count()
//    {
//        return MergeFileList.Count;
//    }


//    public void RemoveAll()
//    {
//        MergeFileList.Clear();
//    }

//}
