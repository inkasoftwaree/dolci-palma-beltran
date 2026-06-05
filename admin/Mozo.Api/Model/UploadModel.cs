using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Mozo.Api.Model
{
    [Serializable()]
    public class UploadModel
    {
        public struct SortedFile
        {
            public int FileIndex { get; set; }
            public string FileName { get; set; }
        }

        public string baseFileName { set; get; }
        public bool MergeFile(string FileName)
        {
            bool rslt = false;
            // parse out the different tokens from the filename according to the convention
            string partToken = ".part_";
            baseFileName = FileName.Substring(0, FileName.IndexOf(partToken));
            string trailingTokens = FileName.Substring(FileName.IndexOf(partToken) + partToken.Length);
            int FileIndex = 0;
            int FileCount = 0;
            int.TryParse(trailingTokens.Substring(0, trailingTokens.IndexOf(".")), out FileIndex);
            int.TryParse(trailingTokens.Substring(trailingTokens.IndexOf(".") + 1), out FileCount);
            // get a list of all file parts in the temp folder
            string Searchpattern = Path.GetFileName(baseFileName) + partToken + "*";
            string[] Files = Directory.GetFiles(Path.GetDirectoryName(FileName), Searchpattern);
            //string[] FilesList = Directory.GetFiles(Path.GetDirectoryName(FileName), Searchpattern);
            //MergeFileManager.Instance.AddFile(FileName);


            //string[] FilesListToDelete = FilesList;
            //  merge .. improvement would be to confirm individual parts are there / correctly in sequence, a security check would also be important
            // only proceed if we have received all the file chunks
            if (Files.Count() == FileCount)
            {
                // use a singleton to stop overlapping processes
                if (!FileMergeModel.Instance.InUse(baseFileName))
                {

                    FileMergeModel.Instance.AddFile(baseFileName);

                    if (File.Exists(baseFileName))
                    {
                        //if (IsFileinUse(new FileInfo(baseFileName)))
                        // {
                        File.Delete(baseFileName);
                        // }
                    }

                    // add each file located to a list so we can get them into 
                    // the correct order for rebuilding the file

                    List<SortedFile> MergeList = new List<SortedFile>();
                    foreach (string File in Files)
                    {
                        baseFileName = File.Substring(0, File.IndexOf(partToken));
                        trailingTokens = File.Substring(File.IndexOf(partToken) + partToken.Length);
                        int.TryParse(trailingTokens.Substring(0, trailingTokens.IndexOf(".")), out FileIndex);
                        MergeList.Add(new SortedFile() {
                            FileName= File,
                            FileIndex = FileIndex
                        });
                    }
                    // sort by the file-part number to ensure we merge back in the correct order
                    List<SortedFile> MergeOrder = MergeList.OrderBy(s => s.FileIndex).ToList();
                    using (FileStream FS = new FileStream(baseFileName, FileMode.Create))
                    {
                        // merge each file chunk back into one contiguous file stream
                        foreach (SortedFile chunk in MergeOrder)
                        {
                            try
                            {
                                using (FileStream fileChunk = new FileStream(chunk.FileName, FileMode.Open))
                                {
                                    fileChunk.CopyTo(FS);
                                    fileChunk.Dispose();
                                }
                                // Delete chunks or parts of transfered file
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                File.SetAttributes(chunk.FileName, FileAttributes.Normal);
                                File.Delete(chunk.FileName);
                            }
                            catch (IOException ex)
                            {
                                throw ex;
                                //File.AppendAllText(
                                //    Path.GetDirectoryName(baseFileName) + @"\Errorlog.txt", ex.Message + Environment.NewLine);
                            }
                        }
                    }
                    rslt = true;

                    //// unlock the file from singleton
                    FileMergeModel.Instance.RemoveFile(baseFileName);
                }

            }
            return rslt;
        }

    }

    public class FileMergeModel
    {
        private static FileMergeModel instance;
        private List<string> FileList;

        private FileMergeModel()
        {
            try
            {
                FileList = new List<string>();
            }
            catch { }
        }

        public static FileMergeModel Instance
        {
            get
            {
                if (instance == null)
                    instance = new FileMergeModel();
                return instance;
            }
        }

        public void AddFile(string BaseFileName)
        {
            FileList.Add(BaseFileName);
        }

        public bool InUse(string BaseFileName)
        {
            return FileList.Contains(BaseFileName);
        }

        public bool RemoveFile(string BaseFileName)
        {
            return FileList.Remove(BaseFileName);
        }

        public int Count()
        {
            return FileList.Count;
        }


        public void RemoveAll()
        {
            FileList.Clear();
        }

    }

}
