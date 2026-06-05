var Mozo = {
    Empresa: {}, // <= 	Módulo de Empresa
    MaestroAdmin: {}, // <= 	Módulo de Maestros del Sistema
    Seguridad: {}, // <= 	Módulo de Seguridad
    Maestro: {}, // <= 	Módulo de Maestros del Usuario
    Condominio: {}, // <= 	Módulo de Administración de Condominios
    GastosPersonales: {}, // <= 	Módulo de Finanzas
    Biblioteca: {}, // <= 	Módulo de Biblioteca
    Soporte: {}, // <= 	Módulo de HelpDesk
    Contabilidad: {}, // <= 	Módulo del Contabilidad
    Boga: {}, // <= 	Módulo de Expedientes


    Variable: {
        Token: 'Token',
        TotalMinuteExtraToken: 3
    },

    Servicio: {
        //setToken: function (value) {
        //    localStorage.setItem('Token', value);
        //    //MZUtil.Storage.set('Token', token)
        //},
        getToken: function () {
            let token = localStorage.getItem(Mozo.Variable.Token);
            let flGet = false;
            if (token !== undefined && token !== null) {
                token = JSON.parse(token);               

                //FeUtcExpiration = parseInt(token.FeUtcExpiration.toString() + '000') + Mozo.Variable.TotalMinuteExtraToken;
                //let FeUtcExpiration = new DateTime(1970, 1, 1).AddTicks(token.FeUtcExpiration);
                let FeUtcExpiration = new Date(parseInt(('' + token.FeUtcExpiration) + '000') - (Mozo.Variable.TotalMinuteExtraToken * 60000));
               // FeUtcExpiration = Date(FeUtcExpiration.getUTCDate .getTime() - (Mozo.Variable.TotalMinuteExtraToken * 60000));


                let FeNow = new Date();
                let FeUtcNow = Date.UTC(FeNow.getUTCFullYear(), FeNow.getUTCMonth(), FeNow.getUTCDate(),
                    FeNow.getUTCHours(), FeNow.getUTCMinutes(), FeNow.getUTCSeconds());
                FeUtcNow = new Date(FeUtcNow);
                //let day = currentDate.getUTCDate();
                //let month = currentDate.getUTCMonth();
                //let year = currentDate.getUTCFullYear();
                //let hours = currentDate.getUTCHours();
                //let minutes = currentDate.getUTCMinutes();
                //let seconds = currentDate.getUTCSeconds();
                
                if (FeUtcNow > FeUtcExpiration) {
                    flGet = true;
                } else {
                    return token;
                }

            } else {
                flGet = true;
            }

            if (flGet === true) {
                $({}).postX({
                    url: 'AccountApi/GetToken',
                    async: false,
                    flLocal: true,
                    flToken: false
                }).done(function (d) {
                    localStorage.setItem(Mozo.Variable.Token, JSON.stringify(d))
                    token = d;
                });
                return token;
            }
        },
        setPath: function (url) {
            Mozo.Servicio.Path = url;
        },
        Path: null
    },
    Path: null,
    setPath: function (url) {
        Mozo.Path = url;
    },
    LargoModal: {
        Chico: 1,
        Mediano: 2,
        Normal: 3,
        Grande: 4,
        MasGrande: 5,
        Completo: 6
    },
    TipoBoton: {
        Nuevo: 1,
        Graba: 2,
        Elimina: 3,
        Busca: 4,
        Reporte: 5,
        Salir: 6,
        Refresca: 7,
        Ejecuta: 8,
        Edita: 9,
        CargaAdjunto: 10
    },
    CoEstadoPagina: {
        Ninguno: 0,
        Nuevo: 1,
        Edicion: 2,
        Preliminar: 3,
        Insertar: 4,
        NuevoPrimeraVez: 5,
        EdicionLote: 6,
        Eliminado: 7
    },
    TipoGeneral: {
        Maestro: {
            Documento: 1,
            Dia: 2,
            Mes: 3,
            Anio: 4,
            EstadoCivil: 5,
            FormatoArchivo: 6,
            DiaSemana: 10,
            TipoPersona: 11
        },
        Seguridad: {
            TipoPagina: 7
        },
        Condominio: {
            CalculoServicio: 8,
            TipoPredio: 9
        }
    },    
    //***********Redireccionar*************//
    irA: function (htmlControl, param) {

        let defaultConfig = {
            w: 0,
            h: 0,
            idForm: null,
            url: null,
            data: null
        };

        let config = $.extend({}, defaultConfig, param);

        let form = document.createElement('form');
        document.body.appendChild(form);
        form.method = 'post';
        form.action = config.url;

        let dataHtmlControl = {};
        if (htmlControl !== null) {
            ;
            dataHtmlControl = Nvl($(htmlControl).data('codigo'), {});
            if (typeof dataHtmlControl === 'string') {
                dataHtmlControl = $.parseJSON(dataHtmlControl);
            }
        }

        let dataSourceForm = {};
        if (config.idForm === null) {
            dataSourceForm = Nvl($('#' + config.idForm).data('codigo'), {});
            if (typeof dataSourceForm === 'string') {
                dataSourceForm = $.parseJSON(dataSourceForm);
            }
        }

        let totalData = $.extend({}, Nvl(dataHtmlControl, {}), Nvl(dataSourceForm, {}), Nvl(config.data, {}));
        $.each(totalData, function (i, n) {
            $(form).addHidden(i, n); 0
        });

        if (config.w > 0) {
            let top = (screen.height - Config.h) / 2;
            let left = (screen.width - Config.w) / 2;
            form.setAttribute("target", "_blank");
            let property = "top=" + top + ",left=" + left + ",toolbar=no,location=no, menubar=no,scrollbars,status, resizable=no,width=" + config.w + ",height=" + config.h;

            //Form.setAttribute("target", "formresult");
            window.open('', "formresult", property);
        } else {
            form.submit();
        }

    }

    //***********Fin Redireccionar*************//
};


// Store a copy of the fetch function
var _oldFetch = fetch;

// Create our new version of the fetch function
window.fetch = function () {

    // Create hooks
    var fetchStart = new Event('fetchStart', { 'view': document, 'bubbles': true, 'cancelable': false });
    var fetchEnd = new Event('fetchEnd', { 'view': document, 'bubbles': true, 'cancelable': false });

    // Pass the supplied arguments to the real fetch function
    var fetchCall = _oldFetch.apply(this, arguments);

    // Trigger the fetchStart event
    document.dispatchEvent(fetchStart);

    fetchCall.then(function () {
        // Trigger the fetchEnd event
        document.dispatchEvent(fetchEnd);
    }).catch(function () {
        // Trigger the fetchEnd event
        document.dispatchEvent(fetchEnd);
    });

    return fetchCall;
};

document.addEventListener('fetchStart', function () {
    KTApp.blockPage();
});

document.addEventListener('fetchEnd', function () {
    KTApp.unblockPage();
});

const fetchResponse = (response) => {
    if (response.ok) {
        return response;
        //throw Error(response.status);
    } else {
        msgPeligro(response.statusText);
    }
}


$.fn.getF = function (customConfig) {
    debugger
    let param = $.param($(this).get(0));
    let defaultConfig = {
        method: 'GET',
        cache: 'no-store',
        flLocal: false,
        flAnonymous: true
    };
    let config = $.extend({}, defaultConfig, customConfig);
    //config.data = data;
    //config.data = data;

    let url = null;
    if (config.flLocal === true) {
        url = Mozo.Path + config.url + '?' + param;
    } else {
        url = Mozo.Servicio.Path + config.url + '?' + param;
        if (config.flAnonymous === true) {
            let token = Mozo.Servicio.getToken();
            config.headers = { "Authorization": 'Bearer ' + token.NoAccessToken }
        }
    }

    delete config.flAnonymous;
    delete config.flLocal;
    delete config.url;
  
    return fetch(url, config)
        .then(fetchResponse)
        .catch(error => {
            let ddd = error;

            debugger
            let Mensaje = null;
            try {
                Mensaje = JSON.parse(error.responseText);
            }
            catch (e) {
                //console.err(e);
                // Return a default object, or null based on use case.
                Mensaje = null;
            }
            if (Mensaje !== null) {
                showMsg(Mensaje);
            }

            KTApp.unblockPage();

        });
};


$.fn.postX = function (customConfig) {
    let defaultConfig = {
        url: null,
        method: 'POST',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        cache: false,
        data: null,
        async: true,
        flLocal: false,
        flToken: true,
        flArray: 0
    };
    let config = $.extend({}, defaultConfig, customConfig);
    let data = {};
    if (config.flArray === 0) {
        data = $(this).get(0);
    } else {
        data = $(this).get();
    }


    if (config.flLocal === true) {
        config.url = Mozo.Path + config.url;
    } else {
        config.url = Mozo.Servicio.Path + config.url;
        if (config.flToken === true) {
            let token = Mozo.Servicio.getToken();
            config.headers = { "Authorization": 'Bearer ' + token.NoAccessToken }
        }
    }

    delete config.flArray;
    delete config.flLocal;
    delete config.flToken;
    if (config.processData === false) {
        config.data = data;
    } else {
        config.data = JSON.stringify(data);
    }

    return $.ajax(config);
};

$.fn.getX = function (customConfig) {
    let data = $(this).get(0);
    let defaultConfig = {
        method: 'GET',
        //contentType: "application/json; charset=utf-8",
        //dataType: "json",
        flLocal: false,
        flToken: true
    };
    let config = $.extend({}, defaultConfig, customConfig);
    //config.data = data;
    config.data = data;
   

    if (config.flLocal === true) {
        config.url = Mozo.Path + config.url;
    } else {
        config.url = Mozo.Servicio.Path + config.url;
        if (config.flToken === true) {
            let token = Mozo.Servicio.getToken();
            config.headers = { "Authorization": 'Bearer ' + token.NoAccessToken }
        }
    }

    //config.data = JSON.stringify(data);
    delete config.flArray;
    delete config.flToken;
    delete config.flLocal;

    return $.ajax(config);
};

var menSeleccionHtmlSelect = "-Seleccionar-";
function SetMensajeSeleccion(_menSeleccionHtmlSelect) {
    menSeleccionHtmlSelect = _menSeleccionHtmlSelect;
}

function Trim(Cadena) {
    if (Cadena === null || Cadena === undefined) { return ''; }
    for (i = 0; i < Cadena.length;) {
        if (Cadena.charAt(i) === " ")
            Cadena = Cadena.substring(i + 1, Cadena.length);
        else
            break;
    }
    for (i = Cadena.length - 1; i >= 0; i = Cadena.length - 1) {
        if (Cadena.charAt(i) === " ")
            Cadena = Cadena.substring(0, i);
        else
            break;
    }
    return Cadena;
}

Date.prototype.toInputDateFormat = function () {
    let yyyy = this.getFullYear().toString();
    let mm = (this.getMonth() + 1).toString(); // getMonth() is zero-based
    let dd = this.getDate().toString();
    // DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss").Replace(' ', 'T')
    //yyyy-MM-ddThh:mm
    return yyyy + "-" + (mm[1] ? mm : "0" + mm[0]) + "-" + (dd[1] ? dd : "0" + dd[0]); // padding
};


Date.prototype.toInputTimeFormat = function () {
    let Hh = this.getHours().toString();
    let Mn = this.getMinutes().toString();
    let Ss = this.getSeconds().toString();
    // DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss").Replace(' ', 'T')
    //yyyy-MM-ddThh:mm
    return (Hh[1] ? Hh : "0" + Hh[0]) + ":" + (Mn[1] ? Mn : "0" + Mn[0]); // padding
};


Number.prototype.toInt = function (nullInt = null) {
    let number = this;
    if (this === undefined || number === null) {
        return nullInt === null ? null : nullInt;
    }
    number = parseInt(number, 10);
    if (isNaN(number)) {
        return nullInt === null ? null : nullInt;
    }
    return parseInt(number, 10);
}

String.prototype.toInt = function (nullInt = null) {
    let number = this;
    if (this === undefined || number === null) {
        return nullInt === null ? null : nullInt;
    }
    number = parseInt(number, 10);
    if (isNaN(number)) {
        return nullInt === null ? null : nullInt;
    }
    return parseInt(number, 10);
}

function ToInt(Numero) {
    if (Numero === undefined) { return null; }
    if (Numero === null) { return null; }
    Numero = parseInt(Numero, 10);
    if (isNaN(Numero)) { return null; }
    return parseInt(Numero, 10);
}

function ToFloat(Decimal, NuDecimal = 4) {
    if (Decimal === undefined) { return null; }
    if (Decimal === null) { return null; }
    let Numero = parseFloat(Decimal, 10);
    if (isNaN(Numero)) { return null; }
    //return parseFloat(Numero, 10).toFixed(NuDecimal);
    return parseFloat(Numero, 10);
}

function Nvl(NoValor, NoNulo) {
    if (typeof NoValor === 'undefined' || NoValor === null || NoValor === '' || NoValor === undefined) {
        return NoNulo;
    } else {
        return NoValor;
    }
}

function ToJson(Cadena) {
    var d = {
        IsJson: false,
        Json: null
    };

    if (Cadena === null) { return d; }
    if (typeof Cadena === 'object') { d.IsJson = true; d.Json = Cadena; }
    if (typeof Cadena === 'undefined') { return d; }
    if (typeof Cadena === 'string') {
        try {
            d.Json = $.parseJSON(Cadena);
            d.IsJson = true;
        }
        catch (err) {
            d.IsJson = false;
        }
    }
    return d;
}


$(document).ajaxStart(function (e) {    
    KTApp.blockPage();
});

$(document).ajaxStop(function (e) {
    KTApp.unblockPage();
    //TerminarProcesoAjax();
});



$(document).ajaxSend(function (e, request, settings) {   

  

});


$(document).ajaxComplete(function (e, request, settings) {    
});

$(document).ajaxSuccess(function (e, request, settings) {
    //if (Nvl(request.responseJSON, -1) !== -1) {
    //    if (request.responseJSON.success === true) {
    //        if (Nvl(request.responseJSON.message, -1) !== -1) {
    //            ShowMsg(request.responseJSON.message);
    //        }
    //    } else {
    //        if (Nvl(request.responseJSON.message, -1) !== -1) {
    //            ShowMsg(request.responseJSON.message);
    //        }
    //    }
    //}
});

$(document).ajaxError(function (event, jqXHR, ajaxSettings, thrownError) {
    debugger
    let Mensaje = null; 
    try {
        Mensaje = JSON.parse(jqXHR.responseText);
    }
    catch (e) {
        //console.err(e);
        // Return a default object, or null based on use case.
        Mensaje = null;
    }
    if (Mensaje !== null) {
        showMsg(Mensaje);
    }

    KTApp.unblockPage();

    //let Mensaje = JSON.parse(jqXHR.responseText);
    //var r = ToJson(jqXHR.responseText);
    //var Message = null, isjson = true;
    //if (r.IsJson === true) {
    //    r = ToJson(r.Json.Message);
    //    if (r.IsJson === true) {
    //        Message = r.Json;
    //    } else {
    //        r = ToJson(jqXHR.responseText);
    //        if (r.IsJson === true) {
    //            msgPeligro(r.Json.Message);
               
    //            return;
    //        }
    //    }
    //}
    //else {
    //    Message = thrownError;
    //}
    //if (Message !== 'abort') {
    //    ShowMsg(Message);
    //}
    //TerminarProcesoAjax();
});


$.ajaxPrefilter(function (options, originalOptions, jqXHR) {
    options.cache = false;
});

$.ajaxSetup({
    cache: false
   
});



function msgExito(msg = null, flProgressBar = false) {
    if (msg === null) { msg = 'Se guardaron los cambios.'; }
    return showMsg({ CoTipoMensaje: 1, NoMensaje: msg }, flProgressBar);
}
function msgInformacion(msg, flProgressBar = false) {
    return showMsg({ CoTipoMensaje: 2, NoMensaje: msg }, flProgressBar);
}
function msgAdvertencia(msg, flProgressBar = false) {
    return showMsg({ CoTipoMensaje: 3, NoMensaje: msg });
}
function msgPeligro(msg, flProgressBar = false) {
    return showMsg({ CoTipoMensaje: 4, NoMensaje: msg });
}


function showMsg(Mensaje, flProgressBar = false) {
    debugger
    let type = null; let icon = null; flAllowDismiss = true; delay = 1000; //
    if (Mensaje.CoTipoMensaje === 1) { type = 'success'; icon = 'flaticon2-check-mark'; }
    else if (Mensaje.CoTipoMensaje === 2) { type = 'info'; icon = 'flaticon2-chat';  }
    else if (Mensaje.CoTipoMensaje === 3) { type = 'warning'; icon = 'flaticon2-exclamation';  }
    else if (Mensaje.CoTipoMensaje === 4) { type = 'danger'; icon = 'flaticon2-cancel'; }
    if (flProgressBar === true) { icon = "fas fa-file-upload"; flAllowDismiss = false; delay = -1;}
    //fas fa-file-upload
    let content = {};
    content.message = Mensaje.NoMensaje;
    content.icon = 'icon ' + icon;
     
    let notify = $.notify(content, {
        type: type,
        allow_dismiss: flAllowDismiss,
        newest_on_top: true,
        //mouse_over: $('#kt_notify_pause').prop('checked'),
        showProgressbar: flProgressBar,
        spacing: 10,
        timer: 2000,
        placement: {
            from: 'bottom', // bottom  top
            align: 'right' //left right center
        },
        offset: {
            x: 30,
            y: 30
        },
        delay: delay,
        z_index: 10000,
        animate: {
            enter: 'animate__animated animate__bounce',
            exit: 'animate__animated animate__bounce'
        }
    });
    return notify;
}


$.fn.Ubigeo = function (Parametro) {
    let Configuracion = {
        IdDepartamento: "CoDepartamento",
        IdProvincia: "CoProvincia",
        IdDistrito: "CoDistrito",
        IdForm: "FrmXXXXASA"
    };

    Configuracion.IdForm = $(this).attr("id");
    $.extend(Configuracion, Parametro);

    let CoDepartamento = $("#" + Configuracion.IdForm + " select[id=" + Configuracion.IdDepartamento + "]");
    let CoProvincia = $("#" + Configuracion.IdForm + " select[id=" + Configuracion.IdProvincia + "]");
    //let CoDistrito = $("#" + Configuracion.IdForm + " select[id=" + Configuracion.IdDistrito + "]");

    $(CoDepartamento).unbind("change").on('change', Configuracion, _loadProvincia);

    $(CoProvincia).unbind("change").on('change', Configuracion, _loadDistrito);
};


function _loadProvincia(e) {

    let Pr = e.data;

    let CoDepartamento = $("#" + Pr.IdForm + " select[id=" + Pr.IdDepartamento + "]");
    let CoProvincia = $("#" + Pr.IdForm + " select[id=" + Pr.IdProvincia + "]");
    let CoDistrito = $("#" + Pr.IdForm + " select[id=" + Pr.IdDistrito + "]");

    $(CoProvincia).empty();
    $(CoDistrito).empty();

    $(CoProvincia).append('<option value="" >Seleccionar..</option>');
    $(CoDistrito).append('<option value="" >Seleccionar..</option>');

    $({ "CoDepartamento": $(CoDepartamento).val() }).getX({
        url: 'Maestro/UbigeoApi/GetAllProvincia',
    }).done(function (d) {
        $.each(d, function (i, item) {
            $(CoProvincia).append("<option value=" + item.CoProvincia + ">" + item.NoProvincia + "</option>");
        });
        $(CoProvincia).val('');
        $(CoDistrito).val('');
    });

}

function _loadDistrito(e) {
    let Pr = e.data;

    let CoDepartamento = $("#" + Pr.IdForm + " select[id=" + Pr.IdDepartamento + "]");
    let CoProvincia = $("#" + Pr.IdForm + " select[id=" + Pr.IdProvincia + "]");
    let CoDistrito = $("#" + Pr.IdForm + " select[id=" + Pr.IdDistrito + "]");

    $(CoDistrito).empty();
    $(CoDistrito).append('<option value="" >Seleccionar..</option>');

    $({ "CoDepartamento": $(CoDepartamento).val(), "CoProvincia": $(CoProvincia).val() }).getX({
        url: 'Maestro/UbigeoApi/GetAllDistrito'
    }).done(function (d) {
        $.each(d, function (i, Item) {
            $(CoDistrito).append("<option value=" + Item.CoDistrito + ">" + Item.NoDistrito + "</option>");
        });
        $(CoDistrito).val('');
    });
}


$.fn.addHidden = function (name, value) {
    return this.each(function () {
        $(this).find("#" + name).remove();
        var input = $("<input>").attr("type", "hidden").attr("name", name).attr("id", name).val(value);
        $(this).append($(input));
    });
};

$.fn.index = function () {
    let configTipoModel = {
        Id: 'IndexModalTipo',
        Tamano: Mozo.LargoModal.Grande,
        IsVisibleHeader: 0,
        BotonExtra: [
            {
                Tipo: Mozo.TipoBoton.Nuevo, Id: "BtnTipoNuevo", Funcion: "tipo.getById", Titulo: "Nuevo",
                DataSet: {
                    "CoEstadoPagina": Mozo.CoEstadoPagina.Nuevo
                }
            }
        ]
    };

    let configPersonaModel = {
        Id: 'IndexModalPersona',
        Tamano: Mozo.LargoModal.Grande,
        IsVisibleHeader: 0,
         BotonExtra: [
            {
                Tipo: Mozo.TipoBoton.Nuevo, Id: "BtnPersonaNuevo", Funcion: "persona.getById", Titulo: "Nuevo",
                DataSet: {
                    "CoEstadoPagina": Mozo.CoEstadoPagina.Nuevo
                }
            }
        ]
    };

    return this.each(function () {
        let data = $(this).data('codigo');
        $(this).unbind("click").on('click', data, function () {
            let filter = $(this).data('codigo');
            let configWinAdd = {
                TxTitulo: filter.TxTitulo,
                IdContainer: filter.IdContainer,
                IdCombo: filter.IdCombo
            }
            let typeModel = $(this).data('model');
            let url = null;
            let configWin = {};
            if (typeModel === 'TipoModel') {
                url = 'Maestro/Tipo/IndexModal';
                configWin = $.extend({}, configTipoModel, configWinAdd);
            } else if (typeModel === 'PersonaModel') {
                url = 'Maestro/Persona/IndexModal'
                configWin = $.extend({}, configPersonaModel, configWinAdd);;
            }
            $(filter).getX({
                url: url, flLocal: true
            }).done(function (d) {
                var WinIndex = new WinX(configWin).Muestra(d);
            }).always(function () {
                debugger
                if (typeModel === 'TipoModel') {
                    // $(CoDepartamento).unbind("change").on('change', Configuracion, _loadProvincia);
                    //$('#DivTipo a[data-toggle="select-tipo"]').unbind("click").on('click', loadTipo(filter));
                    //$('#' + filter.IdContainer + 'select[id=' + filter.IdCombo + ']').unbind("click").on('click', loadTipo);
                    //loadTipo(filter);
                } else if (typeModel === 'PersonaModel') {
                    //$('#' + filter.IdContainer + 'select[id=' + filter.IdCombo + ']').unbind("click").on('click', loadPersona);
                    //    $(CoDepartamento).unbind("change").on('change', Configuracion, _loadProvincia);
                    //$('#DivPersona a[data-toggle="select-persona"]').unbind("click").on('click', filter, loadPersona);
                }

                //if (filter.IdCombo !== null || filter.IdCombo !== undefined) {
                    
                //    $('#Win' + configWin.Id).on('hidden.bs.modal', function () {
                //        if (typeModel === 'TipoModel') {
                //            loadTipo(filter);
                //        } else if (typeModel === 'PersonaModel') {
                //            loadPersona(filter);
                //        }
                //        //executeFunctionByName(filter.IdCombo, window, {});
                //    });
                //}
            });

        });
    });
};


function executeFunctionByName(functionName, context/*, args */) {
    let args = Array.prototype.slice.call(arguments, 2);
    let namespaces = functionName.split(".");
    let func = namespaces.pop();
    for (let i = 0; i < namespaces.length; i++) {
        context = context[namespaces[i]];
    }
    return context[func].apply(args, context);
}



function FormatoFecha(Fecha) {
    if (Nvl(Fecha, '') !== '') {

        var NuAnno = Fecha.substr(0, 4);
        var NuMes = Fecha.substr(4, 2);
        var NuDia = Fecha.substr(6, 2);

        return NuDia.toString() + "/" + NuMes.toString() + "/" + NuAnno.toString();

    } else {
        return "";
    }
}


$.fn.prmDisabled = function () {
    var frm = this;
    var hidden = $(this).find('input[type = "hidden"]');
    $(this).find("select[disabled='disabled'], input[disabled='disabled']").each(function () {
        $(frm).find('#' + $(this).attr('name')).remove();
        var input = $("<input>").attr("type", "hidden").attr("name", $(this).attr('name')).attr("id", $(this).attr('name')).val($(this).attr('value'));
        $(frm).append($(input));
    });
};

//***Paginar***//
$.fn.tablaFuncional = function (param) {
    let config = {
        pageIndex: 0,
        //pageSize: 10,
        pagerId: null,
        data: null
    };
    $.extend(config, param);
    config.pagerId = $(this).attr('id');
    let IdCss = config.pagerId;
    if (config.pagerId !== undefined && config.pagerId !== null) {
        IdCss = IdCss.toLowerCase();
    }
    $('#PgC' + config.pagerId).unbind("click").on('click', 'a', function () {
        executeFunctionByName(config.funcion, window, this);
    });

    
};

PaginaActiva = function (IdTabla) {
    let Pagina = {};
    let PaginaActiva = $("#PgA" + IdTabla);
    if (PaginaActiva !== undefined) {
        Pagina = $(PaginaActiva).data('activepage');
    }
    return Pagina;
};
$.fn.PaginaActiva = function (IdTabla) {
    let Pagina = {};
    let Criterio = Nvl($(this).get(0), {});
    let _PaginaActiva = $("#PgA" + IdTabla);
    if (_PaginaActiva !== undefined) {
        Pagina = $(PaginaActiva).data('activepage');
    }

    Criterio = $.extend({}, Criterio, Pagina);
    return Criterio;
};



//function onClickOrdenaTablaFuncional(e) {
//    var pr = e.data;
//    //var txtpagina = '&NUPAGINAACTUAL=' + fPaginaActual();
//    var ordena = [];
//    var itemOrdenaSeleccionado = eval('(' + $(this).data('ordenatabla') + ')');
//    var priority = 1;
//    $('#' + pr.tabla + ' .ordenatablafuncional').each(function () {
//        var itemOrdena = eval('(' + $(this).data('ordenatabla') + ')');
//        //Actualizar el orden seleccionado
//        if (itemOrdenaSeleccionado.property === itemOrdena.property) {
//            if (itemOrdena.direction === 'ASC') { itemOrdena.direction = 'DESC'; } else { itemOrdena.direction = 'ASC'; }
//            itemOrdena.priority = 0;
//        } else {
//            itemOrdena.priority = priority;
//            priority = priority + 1;
//        }
//        ordena.push(itemOrdena);
//    });

//    //var criterioOrden = '';
//    //if (ordena.length > 0) {
//    //    criterioOrden = 'sort=' + JSON.stringify(ordena);
//    //}
//    var criterio = $.extend({}, pr.data, itemPaginaSeleccionado, ordena);
//    window[pr.funcion](e, criterio);
//}

//function onClickPaginaTablaFuncional(e) {
//    var pr = e.data;
//    if (pr.data === null) {
//        pr.data = {};
//    }
//    var ordena = [];
//    var PaginaSeleccionada = eval('(' + $(this).data('codigo') + ')');
//    //var txtpagina = '&NUPAGINAACTUAL=' + itemPaginaSeleccionado.pagina;
//    $('#' + pr.idTabla + ' .ordenatablafuncional').each(function () {
//        var itemOrdena = eval('(' + $(this).data('ordenatabla') + ')');
//        ordena.push(itemOrdena);
//    });
//    var criterio = $.extend({}, pr.data, PaginaSeleccionada, ordena);
//    $(this).data('codigo', criterio);

//    // $(this).unbind("click").on('click', Configuracion, _loadProvincia);
//    // executeFunctionByName(pr.funcion, window, $(this));
//    executeFunctionByName(pr.funcion, window, $(this));

//    //var fn = window[pr.funcion];
//    //fn.call($(this));
//}


//***Fin Paginar***//


//Modal View Image Zoom

function VerZoomImage(ObjImg) {
    let div = document.getElementById("divZoom");   // Get the <ul> element with id="myList"
    if (div !== undefined || div !== null) {
        $('body').find('#divZoom').remove();
    }
    div = document.createElement("div");
    div.setAttribute("id", "divZoom");
    var span = document.createElement("span");
    span.setAttribute("class", "closezoom");
    span.innerHTML = "&times;";

    let Img = document.createElement("img");

    //if (ObjImg.tagName === 'DIV') {

    //    Img = document.createElement("img");
    //   /// Img = document.createElement("div");

    //} else {
    //    Img = document.createElement("img");

    //}

    Img.setAttribute("id", "imgZoom");
    Img.setAttribute("class", "modalcontentzoom");




    let p = document.createElement("p");
    p.setAttribute("id", "captionZoom");
    div.appendChild(span);
    div.insertBefore(Img, div.nextSibling);
    div.insertBefore(p, div.nextSibling);
    document.body.appendChild(div);

    div.style.display = "block";


    if (ObjImg.tagName === 'DIV') {


        let style = ObjImg.currentStyle || window.getComputedStyle(ObjImg, false),
            url = style.backgroundImage.slice(4, -1).replace(/"/g, "");


        Img.src = url;


    } else {
        Img.src = ObjImg.src;

    }
    Img.setAttribute("onerror", "this.style.display='none';");
    //

    if (ObjImg.tagName === 'DIV') {
        p.innerHTML = ObjImg.title;

    } else {
        p.innerHTML = ObjImg.alt;
    }


    span.onclick = function () {
        div.style.display = "none";
        $('body').find('#divZoom').remove();
    }
}

function PrintElem(elem) {
    var mywindow = window.open('', 'PRINT');//, 'height=400,width=600');

    mywindow.document.write('<html><head><title>' + document.title + '</title>');
    mywindow.document.write('<link rel="stylesheet" type="text/css" href="' + Mozo.Path + 'app-assets/css/bootstrap.css" />');
    mywindow.document.write('<link rel="stylesheet" type="text/css" href="' + Mozo.Path + 'app-assets/css/bootstrap-extended.css" />');
    mywindow.document.write('<link rel="stylesheet" type="text/css" href="' + Mozo.Path + 'app-assets/css/colors.css" />');
    mywindow.document.write('<link rel="stylesheet" type="text/css" href="' + Mozo.Path + 'app-assets/css/components.css" />');
    mywindow.document.write('<style> @page { margin-top: 15mm; margin-bottom: 15mm;} .card { margin-bottom:0; }  </style>');



    mywindow.document.write('</head>');
    mywindow.document.write('<body> ');
    //mywindow.document.write('<link rel="stylesheet" type="text/css" href="' + Mozo.Path + 'app-assets/css/bootstrap.css" />');
    //mywindow.document.write('<h1>' + document.title + '</h1>');
    mywindow.document.write(document.getElementById(elem).innerHTML);
    mywindow.document.write('</body></html>');

    mywindow.document.close(); // necessary for IE >= 10
    mywindow.focus(); // necessary for IE >= 10*/

    mywindow.print();
    mywindow.close();

    return true;
}


(function (MZUtil, $, undefined) {

    MZUtil.Storage = function () {
        //var name = null;
        return {
            set: function (k, value) {
                localStorage.setItem(k, value);
                //localStorage.setItem(k, JSON.stringify(value));
            },
            get: function (k) {
                var data = localStorage[k];

                if (data === undefined) throw 'Key no inicializada';

                //return JSON.parse(data);
                return data;
            },
            remove: function (k) {
                localStorage.removeItem(k);
            }
        };
    };

    MZUtil.getPersona = function (e) {
        debugger
        let Pr = e.data;
        //$('#DivPersona > #TblPersona').tablaFuncional({ funcion: persona.nameSpace + 'getAll' }); Pr.IdDepartamento
        let data = $(this).data('codigo');
        let Combo = $('#' + Pr.IdContainer + ' #' + Pr.IdCombo);
        $(Combo).empty();
        //$(Combo).append('<option>Seleccionar..</option>');
        $(data).getX({
            url: 'Maestro/PersonaApi/GetById',
        }).done(function (item) {
            $(Combo).append('<option selected="selected" value="' + item.CoPersona + '">' + item.NoNombreCompleto + '</option>');
            $('#WinIndexModalPersona').modal("hide");
                    // $('#ModalFondo' + Me.Id).remove(); IndexModalPersona
        });
    };


    MZUtil.getTipo = function (e) {
        debugger
        let Pr = e.data;
        let data = $(this).data('codigo');
        let Combo = $('#' + Pr.IdContainer + ' #' + Pr.IdCombo);
        $(Combo).empty();
        //$(Combo).append('<option>Seleccionar..</option>');
        $(data).postX({
            url: 'Maestro/TipoApi/GetById',
        }).done(function (item) {
            $(Combo).append('<option selected="selected" value="' + item.CoTipo + '">' + item.NoTipo + '</option>');
        });
    };

    MZUtil.accion = function (data) {
        let NoAccion = null;
        if (data.CoEstadoPagina === Mozo.CoEstadoPagina.Nuevo) {
            NoAccion = 'Insert';
        } else if (data.CoEstadoPagina === Mozo.CoEstadoPagina.Edicion) {
            NoAccion = 'Update';
        }
        return NoAccion;
    };

    $.fn.loadImage = function (configThis = {}) {
        debugger
        return this.each(function () {
            debugger
            let img = $(this).get(0);
            let tag = $(img).prop("tagName");
            let data = $(img).data('codigo');
            let configExternal = $(img).data('config');
            let config = $.extend({}, {}, configExternal, configThis);
            if (config.url === undefined) { return; }
            $(data).getX(config).done(function (response) {
                if (response === undefined) {
                    response = Mozo.Path + 'assets/media/users/blank.png';
                }
                if (tag === 'IMG') {
                    $(img).attr('src', response);
                } else {
                    $(img).css('background-image', 'url(' + response + ')');
                }
            });
        });
    };

    MZUtil.b64toBlob = function (b64Data, contentType = '', sliceSize = 512) {
        const byteCharacters = atob(b64Data);
        const byteArrays = [];

        for (let offset = 0; offset < byteCharacters.length; offset += sliceSize) {
            const slice = byteCharacters.slice(offset, offset + sliceSize);

            const byteNumbers = new Array(slice.length);
            for (let i = 0; i < slice.length; i++) {
                byteNumbers[i] = slice.charCodeAt(i);
            }

            const byteArray = new Uint8Array(byteNumbers);
            byteArrays.push(byteArray);
        }

        const blob = new Blob(byteArrays, { type: contentType });
        return blob;
    };

    MZUtil.downloadFile = function (e) {
        debugger
        let pr = e.data;
        let data = $(this).data('codigo');
        //let data = JSON.parse(this.dataset.codigo);
        $(data).getF({
            url: pr.url,
        }).then(resp => resp.json())
            .then(json => {
                let file = json.file;
                let blob = MZUtil.b64toBlob(file.fileContents, file.contentType);
                let urlBlob = window.URL.createObjectURL(blob);
                let a = document.createElement('a');
                a.style.display = 'none';
                a.href = urlBlob;
                a.download = file.fileDownloadName;
                document.body.appendChild(a);
                a.click();
                window.URL.revokeObjectURL(urlBlob);
            });
      
    };

   

    //$.fn.downloadFile = function (configThis = {}) {
    //    return this.each(function () {
    //        debugger
    //        let a = $(this).get(0);          
    //        let data = $(a).data('codigo');
    //        let configExternal = $(a).data('config');
    //        let config = $.extend({}, {}, configExternal, configThis);
    //        if (config.url === undefined) { return; }
    //        $(data).getX(config).done(function (response) {
    //            debugger
    //            let ss = "ddd";

    //        });
    //    });
    //};

    $.fn.confirm = function () {
        let config = $(this).get(0);
        $.each(config.list, function (i, item) {           
            $('#' + config.idContainer + ' a[data-toggle="' + item.command + '-' + config.nameSpace + '"]').unbind('click').on('click', 
                function (e) {
                    //let mee = $(this);
                    let title = $(this).attr('title');                   
                    let data = $(this).data('codigo');
                    let icon = null;
                    let text = null;
                    if (item.command === 'state') {
                        icon = 'question';
                        text = 'Cambiar estado del registro';
                        
                    } else if (item.command === 'delete') {
                        icon = 'question';
                        text = '¿Esta seguro de eliminar el registro?';
                    }

                    Swal.fire({
                        title: title,
                        text: text,
                        icon: icon,
                        showCancelButton: true,
                        confirmButtonText: "Si",
                        cancelButtonText: "Cancelar",
                        reverseButtons: true
                    }).then(function (result) {
                        if (result.value) {
                            executeFunctionByName(config.nameSpace + '.' + item.function, window, data);
                        } else if (result.dismiss === "cancel") {}
                    });
                }

            );
        });
    };
        
  
   


}(window.MZUtil = window.MZUtil || {}, jQuery));


DefaultOptionValidate = {
    //validateHiddenInputs: false,
    errorClass: "text-danger",
    validClass: "text-success",
    //errorElement: "small",
    rules: {
        field: {
            alphanumeric: true
        }
    },

    //wrapper: "p class='text-left'",
    ignoreTitle: true,
    highlight: function (element) { $(element).addClass('border-danger'); },
    unhighlight: function (element) {
        $(element).removeClass('border-danger');
        //$(element).addClass('border-success');
    },
    errorPlacement: function (error, element) {
        // if the input has a prepend or append element, put the validation msg after the parent div success
        if (element.parent().hasClass('input-group')) {
            error.insertAfter(element.parent());
            // else just place the validation message immediatly after the input
        } else {
            error.insertAfter(element);
        }
    }
};



$.fn.appendJson = function () {
    let form = this;
    let Codigo = $(form).data('codigo');
    if (Nvl(Codigo, -1) !== -1) {
        let ParametroJson = Codigo;
        if (typeof Codigo === 'string') {
            ParametroJson = $.parseJSON(Codigo);
        }
        $.each(ParametroJson, function (name, value) {
            $(form).addHidden(name, value);
        });
    }


    return form;
   // return jsonDataExtra === null ? returnArray : $.extend({}, returnArray, jsonDataExtra);

};


$.fn.ToJson = function (jsonDataExtra = null) {
    let IdContainer = $(this).attr('id');
    let EsFormulario = $(this).is("form"); //true or false $(this).prev().is("form")
    let EsBoton = $(this).is("button");
    let EsA = $(this).is("a");
    let EsI = $(this).is("i");
    let EsDiv = $(this).is("div");
    let returnArray = {};
    if (EsFormulario || EsDiv) {
        //let Index = -1;
        $("#" + IdContainer + " input, #" + IdContainer + " select, #" + IdContainer + " textarea").each(function (index, control) {
            // let control = this;
            if ($(control).is("input")) {

                if ($(control).prop("type") === "text" || $(control).prop("type") === "datetime" || $(control).prop("type") === "date") {
                    if (Nvl($(control).val(), null) !== null) {
                        returnArray[$(control).prop("name")] = $(control).val();
                    }
                } else if ($(control).prop("type") === "number") {
                    if ($(control).data("type") === 'float') {
                        returnArray[$(control).prop("name")] = ToFloat($(control).val());
                    } else {
                        returnArray[$(control).prop("name")] = ToInt($(control).val());
                    }
                } else if ($(control).prop("type") === "checkbox") {
                    if (Nvl($(control).prop("name"), null) !== null) {
                        if ($(control).is(':checked')) {
                            returnArray[$(control).prop("name")] = 1;
                        } else {
                            returnArray[$(control).prop("name")] = 0;
                        }
                    }
                } else if ($(control).prop("type") === "password") {
                    if (Nvl($(control).val(), null) !== null) {
                        returnArray[$(control).prop("name")] = $(control).val();
                    }
                } else if ($(control).prop("type") === "email") {
                    if (Nvl($(control).val(), null) !== null) {
                        returnArray[$(control).prop("name")] = $(control).val();
                    }
                } else if ($(control).prop("type") === "tel") {
                    if (Nvl($(control).val(), null) !== null) {
                        returnArray[$(control).prop("name")] = $(control).val();
                    }
                } else if ($(control).prop("type") === "time") {
                    if (Nvl($(control).val(), null) !== null) {
                        returnArray[$(control).prop("name")] = $(control).val();
                    }
                }
                //email
                //

            } else if ($(control).is("select")) {
                if ($(control).data("type") === 'int') {
                    returnArray[$(control).prop("name")] = ToInt($(control).val());
                } else {
                    returnArray[$(control).prop("name")] = $(control).val();
                }
            } else if ($(control).is("textarea")) {
                if (Nvl($(control).val(), null) !== null) {
                    returnArray[$(control).prop("name")] = $(control).val();
                }
            }



        });
        let Codigo = null;

        if (IdContainer === null || IdContainer === undefined) {
            Codigo = $(this).data('codigo');
        } else {
            Codigo = $('#' + IdContainer).data('codigo');
        }

        if (Nvl(Codigo, -1) !== -1) {
            let ParametroJson = Codigo;
            if (typeof Codigo === 'string') {
                ParametroJson = $.parseJSON(Codigo);
            }
            returnArray = $.extend({}, returnArray, ParametroJson);
        }
    }
    else if (EsBoton === true || EsA === true || EsI === true) {
        if ($(this).data('codigo') !== null !== $(this).data('codigo') !== undefined) {
            returnArray = $(this).data('codigo');
        }
    }
    else {
        let Item = this.get(0);
        if (Item !== undefined) {
            returnArray = Nvl(Item.codigo, {});
        }
    }

    return jsonDataExtra === null ? returnArray : $.extend({}, returnArray, jsonDataExtra);

};


function WinX(Configuracion) {
    var ConfiguracionXDefecto = {
        Id: '1',
        IsVisibleHeader: 1,
        IsVisibleFooter: 1,
        Tamano: Mozo.LargoModal.Normal,
        FuncionBusca: null,
        Titulo: null,
        SubTitulo: null,
        BotonGraba: null, //{ Funcion:"", Tab:"", FlCerrar: false }
        BotonExtra: [], // [Tipo:Mozo.... Id:"Btn1", Funcion:"", Titulo:"", Tab:"", DataSet]
        EndFunctionWin: null
    };
    $.extend(ConfiguracionXDefecto, Configuracion);
    var Cnf = ConfiguracionXDefecto;

    //this.data = null;
    this.Id = Cnf.Id;
    this.Tamano = Cnf.Tamano;
    this.Titulo = Cnf.Titulo;
    this.DataSet = null;
    this.SubTitulo = Cnf.SubTitulo;
    this.BotonGraba = Cnf.BotonGraba; //{ Funcion:"", Tab:"", FlCerrar: false }
    this.BotonExtra = Cnf.BotonExtra; // OtrosBotones:[Tipo:Mozo.... Id:"Btn1", Funcion:"", Titulo:"", Tab:"",FlCerrar:false]
    this.DataSet = null;
    this.Muestra = function (data, DataSet) {
        if (DataSet !== null || DataSet !== undefined) {
            this.DataSet = DataSet;
        }
        var Me = this;
        var Win = document.getElementById("Win" + this.Id);
        if (Win !== undefined || Win !== null) {
            $('body').find('#Win' + this.Id).remove();
            $('#ModalFondo' + this.Id).remove();
        }

        if (this.BotonGraba !== null) {

            //var NuGraba = this.BotonExtra.filter(x => { return x.Id === "BtnGraba"; }).length;
            var NuGraba = this.BotonExtra.filter(function (x) { return x.Id === "BtnGraba"; }).length;

            if (NuGraba === 0) {
                BotonGraba = {
                    Tipo: Mozo.TipoBoton.Graba,
                    Id: "BtnGraba",
                    Titulo: "Graba",
                    DataSet: this.BotonGraba.DataSet,
                    FlCerrar: this.BotonGraba.FlCerrar,
                    Funcion: this.BotonGraba.Funcion,
                    Tab: this.BotonGraba.Tab
                };
                this.BotonExtra.splice(0, 0, BotonGraba);
            }
        }


        var ClassTamano = '';
        if (Cnf.Tamano === Mozo.LargoModal.Chico) {
            ClassTamano = ' modal-xs';
        } else if (Cnf.Tamano === Mozo.LargoModal.Mediano) {
            ClassTamano = ' modal-sm';
        } else if (Cnf.Tamano === Mozo.LargoModal.Grande) {
            ClassTamano = ' modal-lg';
        } else if (Cnf.Tamano === Mozo.LargoModal.MasGrande) {
            ClassTamano = ' modal-xl';
        } else if (Cnf.Tamano === Mozo.LargoModal.Completo) {
            ClassTamano = ' modal-fluid';
        }


        Win = document.createElement("div");
        Win.setAttribute("id", "Win" + this.Id); Win.setAttribute("name", "Win" + this.Id);
        Win.setAttribute("class", "modal fade"); // modal fade text-left show
        Win.setAttribute("data-focus-on", "input:first");
        Win.setAttribute("role", "dialog");
        Win.setAttribute("aria-hidden", "true");
        Win.setAttribute("tabindex", "-1");
        //modal-dialog-centered 
        var DivTamano = document.createElement("div");
        DivTamano.setAttribute("class", "modal-dialog modal-dialog-scrollable" + ClassTamano);
        DivTamano.setAttribute("role", "document");
        DivTamano.setAttribute("id", "WinTamano" + this.Id); DivTamano.setAttribute("name", "DivTamano" + this.Id);

        var DivModalContent = document.createElement("div");
        DivModalContent.setAttribute("class", "modal-content");

        //Beigin:: Nuevo
        DivModalContent.setAttribute("style", "border-color:black !important;");
        //End:: Nuevo

        DivModalContent.setAttribute("id", "DivModalContent" + this.Id); DivModalContent.setAttribute("name", "DivModalContent" + this.Id);


        var DivCabecera = document.createElement("div");
        DivCabecera.setAttribute("class", "modal-header"); //navbar-dark d-block cursor-move
        DivCabecera.setAttribute("id", "DivCabecera" + this.Id); DivCabecera.setAttribute("name", "DivCabecera" + this.Id);



        var H4Titulo = null;
        if (this.Titulo !== null) {
            H4Titulo = document.createElement("h5");
            H4Titulo.setAttribute("class", "modal-title");
            H4Titulo.setAttribute("id", "H4Titulo" + this.Id); H4Titulo.setAttribute("name", "H4Titulo" + this.Id);
            $(H4Titulo).text(Cnf.Titulo);
        }

        let BtnCerrarX = document.createElement("button");
        BtnCerrarX.setAttribute("type", "button");
        BtnCerrarX.setAttribute("class", "close");
        BtnCerrarX.setAttribute("data-dismiss", "modal");
        BtnCerrarX.setAttribute("aria-label", "Close");
        BtnCerrarX.setAttribute("id", "BtnCerrarX" + this.Id); BtnCerrarX.setAttribute("name", "BtnCerrarX" + this.Id);

        let SpanCierre = document.createElement("i");
        SpanCierre.setAttribute("aria-hidden", "true");
        SpanCierre.setAttribute("class", "ki ki-close");
        //SpanCierre.innerHTML = "&times;";
        BtnCerrarX.appendChild(SpanCierre);

        if (H4Titulo !== null) {
            DivCabecera.appendChild(H4Titulo);
        }
        DivCabecera.appendChild(BtnCerrarX);


        let DivContenido = document.createElement("div");
        DivContenido.setAttribute("class", "modal-body");
        // DivContenido.setAttribute("style", "overflow-y: scroll; overflow-x:hidden; max-height: calc(100vh - 180px);");

        DivContenido.setAttribute("id", "DivContenido" + this.Id); DivContenido.setAttribute("name", "DivContenido" + this.Id);
        $(DivContenido).css("background-color", "#fff");

        let DivPie = document.createElement("div");
        DivPie.setAttribute("class", "modal-footer");
        DivPie.setAttribute("id", "DivPie" + this.Id); DivModalContent.setAttribute("name", "DivPie" + this.Id);


        if (Cnf.IsVisibleHeader === 1) {
            DivModalContent.appendChild(DivCabecera);
        }
        DivModalContent.appendChild(DivContenido);


        if (Cnf.IsVisibleFooter === 1) {
            DivModalContent.appendChild(DivPie);
        }




        DivTamano.appendChild(DivModalContent);
        Win.appendChild(DivTamano);

        document.body.appendChild(Win);

        if (data !== null) {
            $(DivContenido).append(data);
        }

        let zIndex = 1041 + (10 * $('.modal:visible').length);
        $(Win).css('z-index', zIndex);


        $(Win).modal({ backdrop: 'static', keyboard: false, show: true });
        //$(Win).draggable({ handle: ".modal-header" });



        $('.modal-backdrop').each(function () {
            var Id2 = $(this).attr('id');
            if (Id2 === null || Id2 === undefined) {
                $(this).attr('id', "ModalFondo" + Me.Id);
            }
        });


        //BtnCerrarX.onclick = function () {
        //$('#Win' + Me.Id).closest(".modal").modal("hide");
        //$('#ModalFondo' + Me.Id).remove();

        // $('body').find('#Win' + Me.Id).remove();

        //};



        let BtnCerrar = document.createElement("button");
        BtnCerrar.setAttribute("type", "button");
        BtnCerrar.setAttribute("class", "btn btn-warning");
        BtnCerrar.setAttribute("data-dismiss", "modal");
        BtnCerrar.setAttribute("accesskey", "S");
        BtnCerrar.innerHTML = '<i class="ft-x"></i> Salir';


        if (Cnf.IsVisibleFooter === 1) {
            DivPie.appendChild(BtnCerrar);
            jQuery.each(this.BotonExtra, function (i, Item) {
                debugger
                if (Item.Funcion !== null && Item.Funcion !== undefined) {
                    let Boton = Me.CreaBoton(Item, Nvl(Me.DataSet, {}));
                    $(Boton).prependTo(DivPie);
                    //if (Item.Tab !== null && Item.Tab !== undefined) {
                    //    $(Boton).addClass('display-hidden ' + Nvl(Item.Tab, ''));
                    //} else {
                    //    let data = $.extend({}, Nvl(Item.DataSet, {}), Nvl(Me.DataSet, {}));
                    //    $(Boton).data('codigo', data);
                    //    //$(Boton).unbind("click").on('click', Me.CreaFuncion(Item));
                    //    $(Boton).removeAttr('onclick').attr('onclick', 'javascript: ' + Item.Funcion + '()');
                    //    //document.getElementById("a").setAttribute("onClick", "javascript: Boo();");
                    //    //$(Boton)
                    //    //$(Boton).unbind("click").on('click', executeFunctionByName(Item.Funcion, window, {}));

                    //}
                }
            });
        }

        $(Win).on('shown.bs.modal', function () {
            $('input:text:visible:first', this).focus();

            //$(this).on('keypress', function (e) {
            //    if (e.keyCode === 13) {
            //        e.preventDefault();
            //    }
            //});

            autosize($('textarea'));
            $('input[type=text], textarea').MaxLongitud();
            $('input[type=text], textarea').AlphaNumeric();

        });


        return Win;
    };

    this.CreaBoton = function (Configuracion, dataSetMe = {}) {
        let NoClase, NoIcono;
        let NoTeclaAcceso = null;
        let NoTitle = null;
        if (Configuracion.Tipo === Mozo.TipoBoton.Nuevo) { NoClase = "btn btn-secondary mr-1"; NoIcono = "fa fa-plus"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.Graba) { NoClase = "btn btn-primary mr-1"; NoIcono = "fa fa-save"; NoTeclaAcceso = "G"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.Elimina) { NoClase = "btn btn-danger mr-1"; NoIcono = "fa fa-trash"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.Busca) { NoClase = "btn btn-info mr-1"; NoIcono = "fa fa-search"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.Reporte) { NoClase = "btn btn-light mr-1"; NoIcono = "fa fa-print"; } //Falta
        if (Configuracion.Tipo === Mozo.TipoBoton.Salir) { NoClase = "btn btn-warning mr-1"; NoIcono = "fa fa-door-closed"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.Refresca) { NoClase = "btn bg-yellow mr-1"; NoIcono = "fa fa-redo-alt"; NoTitle = "Actualizar"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.Ejecuta) { NoClase = "btn btn-purple mr-1"; NoIcono = "fa fa-bolt"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.Edita) { NoClase = "btn btn-primary mr-1"; NoIcono = "fa fa-pencil-alt"; }
        if (Configuracion.Tipo === Mozo.TipoBoton.CargaAdjunto) { NoClase = "btn btn-secondary mr-1"; NoIcono = "fa fa-paperclip"; }




        //let Btn = $('<button/>',
        //    {                
        //        type: 'button',
        //        class: NoClase,
        //        id: Configuracion.Id,
        //        name: Configuracion.Id,

        //    });


        var Btn = document.createElement("button");
        Btn.setAttribute("type", "button");
        Btn.setAttribute("class", NoClase);
        Btn.setAttribute("id", Configuracion.Id);
        Btn.setAttribute("name", Configuracion.Id);
        if (NoTeclaAcceso !== null) {
            $(Btn).attr('accesskey', NoTeclaAcceso);
            //Btn.setAttribute("accesskey", NoTeclaAcceso);
        }
        if (NoTitle !== null) {
            $(Btn).attr('title', title);
            //Btn.setAttribute("title", title);
        }

        let data = $.extend({}, Nvl(Configuracion.DataSet, {}), dataSetMe, {});
        //$(Btn).data('codigo', data);
        //$(Btn).removeAttr('onclick').attr('onclick', 'javascript: ' + Configuracion.Funcion + '()');

        $(Btn).attr('data-codigo', JSON.stringify(data));
        //window[fnstring]
        //var codeToExecute = "My.Namespace.functionName()";
        //let fn = new Function(Configuracion.Funcion);
        $(Btn).html('<i class="' + NoIcono + '"></i>' + (Nvl(Configuracion.Titulo, '') === '' ? '' : ' ' + Configuracion.Titulo));
        $(Btn).unbind("click").on('click', function () {
            executeFunctionByName(Configuracion.Funcion, window, this);
        });

        //$("#dataTable tbody tr").on("click", function () {
        //    console.log($(this).text());
        //});

        // 
        //$(Btn).attr('onclick', 'javascript: ' + Configuracion.Funcion + '()');
       
       
        //Btn.innerHTML = '<i class="' + NoIcono + '"></i>' + (Nvl(Configuracion.Titulo, '') === '' ? '' : ' ' + Configuracion.Titulo);
        return Btn;
    };

    //this.CreaFuncion = function (Item) {
    //    let Me = this;
    //    let Funcion = window[Item.Funcion];
    //    if (Item.FlCerrar === true) {
    //        Funcion = (function () {
    //            let CacheFuncion = window[Item.Funcion];
    //            return function () {
    //                let result = CacheFuncion.apply(this, arguments);
    //                $('#Win' + Me.Id).modal("hide");
    //                // $('#ModalFondo' + Me.Id).remove(); IndexModalPersona
    //                //$('body').find('#Win' + Me.Id).remove();
    //                return result;
    //            };
    //        })();
    //    }
    //    return Funcion;
    //};

    //this.BotonTab = function (TabId) {
    //    let Me = this;
    //    jQuery.each(this.BotonExtra, function (i, Item) {
    //        let BotonX = $('#Win' + Me.Id + ' #DivPie' + Me.Id + ' button[id=' + Item.Id + ']');

    //        let data = $.extend({}, Nvl(Item.DataSet, {}), Nvl(Me.DataSet, {}));
    //        $(BotonX).data('codigo', data);

    //        if (TabId === Item.Tab && Item.Tab !== undefined) {
    //            $(BotonX).removeClass('display-hidden');
    //            $(BotonX).unbind("click").on('click', Me.CreaFuncion(Item));
    //        } else {
    //            $(BotonX).addClass('display-hidden');
    //        }
    //    });
    //};
}



$.fn.Tecla13 = function (Funcion) {

    $(this).unbind("keydown").on('keydown', function (e) {
        var key = e.which;
        if (key === 13) {
            Funcion();
            e.preventDefault();
            //return false;
        }
    });
};



$.fn.AlphaNumeric = function () {
    // Controla Unicode CHARACTER permitidos y no permitidos
    // https://www.w3schools.com/jsref/tryit.asp?filename=tryjsref_event_key_keycode
    $(this).unbind("keypress").on('keypress', function (e) {
        let key = e.which || e.keyCode;

        //Números
        if (key >= 48 && key <= 57) {
            return true;
        }
        //Letras desde la a la z, minusculas
        if (key >= 97 && key <= 122) {

            return true;
        }
        //Letras desde la a la z, mayusculas
        if (key >= 65 && key <= 90) {
            return true;
        }



        // Los Unicode CHARACTER permitidos
        let OtherCharacterSpecial = [193, 201, 205, 209, 211, 218, 225, 233, 237, 241, 243, 250, 13, 32, 34, 35, 38, 40, 41, 42, 44, 45, 46, 58, 59, 64, 95];

        //if ($(this).hasClass('nombreop')) {
        //    // Los Unicode CHARACTER permitidos
        //    OtherCharacterSpecial = [32, 34, 40, 41, 44, 45, 46, 58, 59, 209, 241];
        //}


        if (OtherCharacterSpecial.indexOf(key) > -1) {

            return true;
        }
        event.preventDefault();
        return false;
    });



};


$.fn.MaxLongitud = function () {

    $(this).each(function () {
        //$(this).css({ "text-align": "right", "width": "70px" });
        if ($(this).attr("maxlength") === undefined) {

            $(this).attr("maxlength", "100");
        }
    });

    //$('#kt_maxlength_1_modal').maxlength({
    //    warningClass: "label label-warning label-rounded label-inline",
    //    limitReachedClass: "label label-success label-rounded label-inline",
    //    appendToParent: true
    //});

    $(this).maxlength({
        warningClass: "label label-warning label-rounded label-inline",
        limitReachedClass: "label label-success label-rounded label-inline",
        appendToParent: true
        //separator: ' de ',
        //preText: 'tienes ',
        //placement: 'top-middle',
        //postText: ' caracteres restantes.',
        //validate: true
        //placement: 'top-left'
    });
};


