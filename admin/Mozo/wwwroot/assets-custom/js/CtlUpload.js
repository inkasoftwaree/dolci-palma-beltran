(function (upload, $, undefined) {
    let _nameSpace = 'upload.';

    upload.idInputFile = null;
    upload.progressOne = null;
    upload.parameter = {};
    upload.id = null;
    upload.prefij = null;
    upload.acceptedFormat = null;
    upload.endProcessFunction = null;
    upload.flPreview = 0;
    upload.flMultiple = 0;
    upload.totalProgress = 0.0;
    upload.totalSize = 0.0;
    upload.filesToUpload = [];
    upload.imageName = null;
    //TxImageName
    //let _Output: [],
    
    function winTemplate() {
        //if (prefij === null) { prefij = 'CtlUpload';}
        //${prefij}
        return `
    <div class="card card-custom gutter-b example example-compact" id="${upload.prefij}Modal" style="margin: auto; display: block; width: 80%;">
        <div class="card-header">
		    <h3 class="card-title">Cargar archivos</h3>
            <div id="spnMensajeUpload" ></div>
		    <div id="${upload.prefij}DivAdjunta" style="display:none;" class="card-toolbar">
		        <button type="button" id="${upload.prefij}BtnAdjunta" class="btn btn-secondary"><i class="fas fa-paperclip"></i> Adjuntar</button>
			</div>
		</div>


        <form id="${upload.prefij}FrmIndex" class="form">
            <div class="card-body">
                <table class="table table-bordered progressTable" role="table" id="${upload.prefij}ProgressTable">
                    <thead>
                        <tr>
                            <th class="text-center">Archivo</th>
                            <th class="text-center">Tamaño</th>
                            <th class="text-center">Progreso</th>
                            <th class="text-center">Eliminar</th>
                        </tr>
                    </thead>
                    <tbody id="${upload.prefij}TableBody"></tbody>
                </table>

               

                    <div class="row pt-1">

                        <div class="col-sm-12 col-md-12">
                                <blockquote class="blockquote text-center">
                                    <p class="mb-0">El peso total de todos los archivos es de <strong title="peso en megabytes o kilobytes" id="${upload.prefij}UploadSize"></strong>.</p>
                                    <footer class="blockquote-footer">
                                            El numero total de archivos es <strong id="${upload.prefij}FileCount" ></strong>.
                                    </footer>
                                </blockquote>
                      </div>
                </div>

                <div class="row">
                    <div class="col-sm-12 col-md-12">
                            <div class="progress">
                               <div id="${upload.prefij}TotalProgress" class="progress-bar progress-bar-striped progress-bar-animated bg-success" role="progressbar" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100" data-total-parts="0" style="width: 0%; text-align: right;">
                            </div>
                        </div>
                    </div>
                </div>
              
         

            <div class="card-footer">
                <button type="button" id="${upload.prefij}BtnLoad" style="display:none;" class="btn btn-primary mr-2"><i class="fas fa-upload"></i>Cargar</button>
                <button type="button" id="${upload.prefij}BtnClear" style="display:none;" class="btn btn-danger mr-2 delete"><i class="fas fa-trash"></i>Limpiar</button>
                <button type="button" id="${upload.prefij}BtnEnd" class="btn btn-warning"><i class="fas fa-window-close"></i>Salir</button>
             </div>

        </form>

    </div>
        `;

    }


    upload.nameSpace = _nameSpace;

    function loadParameter(inputFile) {
        //upload.idInputFile = idInputFile;

        upload.parameter = $(inputFile).data('codigo'); //document.getElementById(idInputFile).dataset.codigo;
        upload.idInputFile = $(inputFile).attr("id");
        upload.id = upload.parameter.Id;
        upload.prefij = upload.parameter.TxPrefij;
        upload.acceptedFormat = upload.parameter.TxAcceptedFormat;
        upload.endProcessFunction = upload.parameter.TxEndProcessFunction;
        upload.flPreview = upload.parameter.FlPreview;
        upload.flMultiple = upload.parameter.FlMultiple;
        upload.imageName = upload.parameter.TxImageName;
    }


    upload.init = function (idInputFile) {
        debugger

        let inputFile = $('#' + idInputFile);
        reset();
        loadParameter(inputFile);
        if (upload.flPreview === 1) {
            $(inputFile).unbind("change").on('change', upload.one);
        } else {
            if (upload.flMultiple === 1) {
                $(inputFile).unbind("change").on('change', upload.multiple);
            } else {
                $(inputFile).unbind("change").on('change', upload.one);
            }
        }

        $('#' + idInputFile).unbind("click").on('click', function () {
            $(this).val('');
        });
    };


    function getFiles(inputFile) {
        let files = [];
        for (let x = 0; x < inputFile.files.length; x++) {
            let file = GetByAttributeArchivo(inputFile.files[x].name);
            let archivo = {
                file: inputFile.files[x],
                NuTamano: inputFile.files[x].size,
                NoArchivo: file.NoArchivo,
                NoExtension: file.NoExtension,
                NoRutaCompleta: file.NoRutaCompleta,
                NoArchivoConExtension: function () {
                    return this.NoArchivo + '.' + this.NoExtension;
                },
                NoArchivoConExtensionId: function () {
                    return this.NoArchivo + 'X' + this.NoExtension;
                }
            };
            files.push(archivo);
        }
        return files;
    }

   
    upload.multiple = function () {
        loadParameter();
        let IdDivFondo = upload.prefij +  'Fondo';
        let DivFondo = document.getElementById(IdDivFondo);
        if (DivFondo === undefined || DivFondo === null) {
            DivFondo = document.createElement("div");
            DivFondo.setAttribute("id", IdDivFondo);
            DivFondo.setAttribute("class", "divZoom");
            DivFondo.innerHTML = winTemplate();
            document.body.appendChild(DivFondo);
            $('a[data-action="close"], #' + upload.prefij + 'BtnEnd').on('click', function () {
                DivFondo.style.display = "none";
                $('body').find('#' + IdDivFondo).remove();
            });
            DivFondo.style.display = "block";
        }


        let inputFile = document.getElementById(upload.idInputFile);
        if (inputFile.files.length === 0) {
            return;
        }

        $('#' + upload.prefij + 'BtnLoad').show();
       
        if (upload.flMultiple === null || upload.flMultiple === undefined) {
            upload.totalProgress = 0.0;
            upload.totalSize = 0.0;
            upload.filesToUpload = [];
            // CtlUpload.Entidad.Output = [];
            $('#' + upload.prefij + 'TableBody').empty();
            $('#' + upload.prefij + 'DivAdjunta').hide();
        } else {
            $('#' + upload.prefij + 'BtnLoad:not(.bound)').addClass('bound').on('click', upload.loadFile);
            $('#' + upload.prefij + 'BtnAdjunta:not(.bound)').addClass('bound').on('click', function () { $('#' + upload.idInputFile).trigger('click'); });
            $('#' + upload.prefij + 'DivAdjunta').show();
        }

        upload.filesToUpload = getFiles(inputFile);

        $.each(upload.filesToUpload, function (i, file) {
            let tr = $('table#' + upload.prefij + 'ProgressTable tr#' + file.NoArchivoConExtensionId());
            if (Nvl($(tr).get(0), '') !== '') {
                msgAdvertencia('Archivo ya existe');
                return;
            }
        });

     
        let htmlOutPut = [];

        let tbody = $('#' + upload.prefij + 'ProgressTable').find('tbody');
        if (tbody === null || tbody === undefined || tbody.length === 0) {
            tbody = $('<tbody>').appendTo('#' + upload.prefij + 'ProgressTable');
        }
       
        $.each(data, function (i, item) {
            alert(data[i].PageName);
        });

        $.each(upload.filesToUpload, function (i, file) {
            let size = getSizeFileHuman(file.NuTamano, false);
            let html =
                '<tr id="' + file.NoArchivoConExtensionId() + '" class="border-bottom-success" >' +
                '<td style="word-wrap:break-word;">' + file.NoArchivoConExtension() + '</td>' +
                '<td style="word-wrap:break-word;">' + size + '</td>' +
                '<td >' +
                '<div style="height: 5px;" class="progress">' +
                '<div style="height:100%;" class="file-progress progress-bar progress-bar-striped progress-bar-animated bg-success" id="' + file.NoArchivoConExtensionId() + '" role="progressbar" data-total-parts="0" data-current-part="0" data-id="' + file.NoArchivoConExtensionId() + '" aria-valuemin="0" aria-valuemax="100" aria-valuenow="0" style="width: 0%;"></div>' +
                '</div>' + //
                '</td>' +
                '<td role="cell" style="status-icon" class="text-center" data-id="' + file.NoArchivoConExtensionId() + '" >' +
                '<button type="button" class="btn btn-danger btn-icon btn-sm removeFile" title="Eliminar archivo" data-fileid="' + file.NoArchivoConExtensionId() + '">' +
                '<i class="fas fa-trash"></i>' +
                '</button>' +
                '</td>' +
                '</tr>';
            htmlOutPut.push(html);
        });

        $('#' + upload.prefij + 'ProgressTable tbody').append(htmlOutPut.join(""));

        let fileIdCounter = $('#' + upload.prefij + 'ProgressTable >tbody >tr').length;
        $('#' + upload.prefij + 'FrmIndex strong#' + upload.prefij + 'FileCount').html(fileIdCounter);
        $('#' + upload.prefij + 'FrmIndex strong#' + upload.prefij + 'UploadSize').html(getSizeFileHuman(getTotalFileSize(), false));

        $('#' + upload.prefij + 'BtnLoad:not(.bound)').addClass('bound').on('click', loadFile);
        $('#' + upload.prefij + 'BtnClear:not(.bound)').addClass('bound').on('click', cancel);
        $('.removeFile:not(.bound)').addClass('bound').on('click', deleteFile);

    };


    upload.one = function () {
        debugger
        if (upload.flMultiple !== 1) {
            upload.progressOne = msgExito("<strong>Subiendo</strong> archivo", true);
            //upload.progressOne.update('message', '<strong>Saving</strong> Page Data.');
            //upload.progressOne.update('type', 'primary');
            upload.progressOne.update('progress', 1);
        }
        //let inputFile = $('#' + idInputFile).get(0);
        
        loadParameter(this);
        //let inputFile = document.getElementById(upload.idInputFile);
        if (this.files.length === 0) {
            return;
        }

        upload.totalProgress = 0.0;
        upload.totalSize = 0.0;
        upload.filesToUpload = [];

        upload.filesToUpload = getFiles(this);


        let file = upload.filesToUpload[0];
        if (upload.acceptedFormat.indexOf(file.NoExtension.toUpperCase()) !== -1) {
            splitFile(file);
            // Begin load image in DIV
            if (upload.flPreview === 1) {
                let reader = new FileReader();
                reader.onloadend = function () {
                    document.getElementById(upload.imageName + upload.id).style.backgroundImage = "url(" + reader.result + ")";
                }
                let filetmp = document.getElementById(upload.idInputFile).files[0];
                if (filetmp) {
                    reader.readAsDataURL(filetmp);
                }
            }
            // End load image in DIV
        } else {
            msgAdvertencia('Formato del archivo adjunto No valido');
        }

      
    };

    function GetByAttributeArchivo(NoRutaCompleta) {
        let obj = null;
        $({ 'NoRutaCompleta': NoRutaCompleta }).getX({
            url: 'UploadApi/GetByAttributeArchivo',
            async: false
        }).done(function (d) {
            obj = d.data;
        });
        return obj;
    }

    function getTotalFileSize() {
        upload.totalSize = 0;
        $.each(upload.filesToUpload, function (index, item) {
            upload.totalSize = upload.totalSize + item.NuTamano;
        });
        return upload.totalSize;
    }

    //_getFileExtencion
    function getFileExtencion(filename) {
        let a = filename.split('.');
        if (a.length === 1 || (a[0] === "" && a.length === 2)) {
            return "";
        }
        return a.pop();
    }

    function getSizeFileHuman(bytes, si) {
        let thresh = si ? 1000 : 1024;
        if (Math.abs(bytes) < thresh) {
            return bytes + ' B';
        }
        let units = si
            ? ['kB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB']
            : ['kB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB'];
        let u = -1;
        do {
            8
            bytes /= thresh;
            ++u;
        } while (Math.abs(bytes) >= thresh && u < units.length - 1);
        return bytes.toFixed(1) + ' ' + units[u];
    }

   
   //getFileExtencion
    function loadFile(e) {
        e.preventDefault();
        $('form#' + upload.prefij + 'FrmIndex div#' + upload.prefij + 'TotalProgress').css("padding", "2px 4px");
        $.each(upload.filesToUpload, function (i, file) {
            //let ext = getFileExtencion(upload.filesToUpload[x].file.name).toUpperCase();
            if (upload.acceptedFormat.indexOf(file.NoExtension.toUpperCase()) !== -1) {
                splitFile(file);
            } else {
                msgAdvertencia('Formato del archivo adjunto No valido');
            }
        });

        $('#' + upload.prefij + 'BtnLoad').hide();
        $('#' + upload.prefij + 'BtnClear').hide();
        $('#' + upload.prefij + 'DivAdjunta').hide();
    };
  

    function splitFile(targetFile) {
        let FileChunk = [];
        let file = targetFile.file;
        let MaxFileSizeMB = .05;
        let ReadBuffer_Size = 1024;
        let BufferChunkSize = MaxFileSizeMB * (ReadBuffer_Size * ReadBuffer_Size);
        let FileStreamPos = 0;
        let EndPos = BufferChunkSize;
        let Size = file.size;
        while (FileStreamPos < Size) {
            FileChunk.push(file.slice(FileStreamPos, EndPos));
            FileStreamPos = EndPos; // jump by the amount read
            EndPos = FileStreamPos + BufferChunkSize; // set next chunk length
        }
        // get total number of "files" we will be sending
        let TotalParts = FileChunk.length;
        let PartCount = 0;
        let Progress = 0;
        // loop through, pulling the first item from the array each time and sending it
        //let chunk = null;

        while (chunk = FileChunk.shift()) {
            PartCount++;
            // file name convention
            let filePartName = targetFile.NoArchivoConExtension() + ".part_" + PartCount + "." + TotalParts;
            // send the file
            fileChunk(chunk, filePartName);
        }
    };


    function totalProgressProcess() {
        upload.totalProgress = upload.totalProgress + Chunk.size;
        $('#' + upload.prefij + 'FrmIndex strong#' + upload.prefij + 'UploadSize').html(getSizeFileHuman(upload.totalProgress, false));
        let totalProgressRatio = ((upload.totalProgress / upload.totalSize) * 100);
        if (totalProgressRatio === Infinity || totalProgressRatio === -Infinity) {
            totalProgressRatio = 100;
        }

        $('form#' + upload.prefij + 'FrmIndex div#' + upload.prefij + 'TotalProgress').css("width", totalProgressRatio + "%");
        $('form#' + upload.prefij + 'FrmIndex div#' + upload.prefij + 'TotalProgress').html(totalProgressRatio.toFixed(2) + "%");
        // <div id="${upload.prefij}TotalProgress" class="progress-bar progress-bar-striped progress-bar-animated bg-success" role="progressbar" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100" data-total-parts="0" style="width: 0%; text-align: right;">

        $('form#' + upload.prefij + 'FrmIndex .file-progress').each(function () {
            let elemnt = $(this);
            let fileId = elemnt.data("id");
            if (fileId === ArchivoObjetivo.NoArchivoConExtensionId()) {
                let currentProgress = elemnt.data("current-part");
                let actualProgress = currentProgress + 1;
                elemnt.data("current-part", actualProgress);
                let currentProgressBar = ((actualProgress / chunksTotal) * 100);
                elemnt.css("width", currentProgressBar.toFixed() + "%");
                //'<div style="height:100%;" class="file-progress progress-bar progress-bar-striped progress-bar-animated bg-success" id="' + file.NoArchivoConExtensionId() + '" role="progressbar" data-total-parts="0" data-current-part="0" data-id="' + file.NoArchivoConExtensionId() + '" aria-valuemin="0" aria-valuemax="100" aria-valuenow="0" style="width: 0%;"></div>' +
                if (currentProgressBar === 100) {
                    elemnt.parent().parent().next().html('<i class="fas fa-check text-success"></i>');
                }
            }
        });
    }

 
    function fileChunk(Chunk, filePartName) {     
        let FD = new FormData();
        FD.append('file', Chunk, filePartName);
        FD.append(upload.prefij, upload.parameter);
        $(FD).postX({
            url: 'UploadApi/Carga',
            contentType: false,
            processData: false,
            flToken: false
        }).done(function (result) {
            let stringLength = filePartName.length;
            let indexOfLastPart = filePartName.lastIndexOf(".part_");
            let lastPart = filePartName.substr(indexOfLastPart, stringLength - indexOfLastPart);
            let parts = lastPart.split('_');
            let chuncksCount = parts[1].split('.');
            let chunkNumber = chuncksCount[0];// Number current the part
            let chunksTotal = chuncksCount[1];// Number total the parts
            
            if (upload.progressOne !== null) {
                let percentageProgress = ((chunkNumber / chunksTotal) * 100) - 1;
                if (result.success !== true) {
                    upload.progressOne.update('progress', percentageProgress);
                } else {
                    //upload.progressOne.update('message', '<strong>Se cargo el archivo a la carpeta temporal.</strong>');
                    upload.progressOne.update('type', 'success');
                    upload.progressOne.update('progress', 100);
                    upload.progressOne.close();
                }
            }

            if (result.success === true) {
                if (upload.flMultiple === 1) {
                    executeFunctionByName(upload.endProcessFunction, window, upload.filesToUpload);
                } else {
                    executeFunctionByName(upload.endProcessFunction, window, upload.filesToUpload[0]);
                }
            }
        });
    };

    function deleteFile(e) {
        e.preventDefault();
        let fileId = $(this).data("fileid");
        for (let i = 0; i < upload.filesToUpload.length; ++i) {
            if (upload.filesToUpload[i].NoArchivoConExtensionId() === fileId)
                upload.filesToUpload.splice(i, 1);
        }
        $(this).parent().parent().remove();

        let fileIdCounter = $('#' + upload.prefij + 'ProgressTable >tbody >tr').length;
        if (fileIdCounter === 0) {
            reset();
        } else {
            $('#' + upload.prefij + 'FrmIndex strong#' + upload.prefij + 'FileCount').html(fileIdCounter);
            $('#' + upload.prefij + 'FrmIndex strong#' + upload.prefij + 'UploadSize').html(getSizeFileHuman(getTotalFileSize(), false));
        }
    }

    //CtlUploadCancela
    function cancel(e) {
        e.preventDefault();
        reset();
    };

    //table#progressTable tr#
    //Private Method
    function reset() {

        $({}).postX({
            url: 'UploadApi/Reset'
        }).done(function (d) {
            toastr.remove();
        });
       
        //CtlUpload.Entidad.Output = [];
        $('#' + upload.idInputFile).empty();
        $('#' + upload.prefij + 'TableBody').empty();
        $('#' + upload.prefij + 'FrmIndex strong#' + upload.prefij + 'FileCount').html("0");
        $('#' + upload.prefij + 'FrmIndex strong#' + upload.prefij + 'UploadSize').html("");
        $('form#' + upload.prefij + 'FrmIndex div#' + upload.prefij + 'TotalProgress').css("width", 0 + "%");
        $('form#' + upload.prefij + 'FrmIndex div#' + upload.prefij + 'TotalProgress').css("padding", "0px");
        $('form#' + upload.prefij + 'FrmIndex div#' + upload.prefij + 'TotalProgress').html("");
        upload.filesToUpload = [];
        upload.totalProgress = 0;
        upload.totalSize = 0;
        upload.progressOne = null;
        $('#divUploadLoad').hide();
        $('#' + upload.prefij + 'BtnClear').hide();
    }



}(window.upload = window.upload || {}, jQuery));


//upload.inicio();

