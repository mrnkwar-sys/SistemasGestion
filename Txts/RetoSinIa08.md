```java

DOMAIN/
    Entities/
        Grupo
            + int Id (get)
            + String Nombre (get/set)

        Departamento
            + int Id (get)
            + String Nombre (get/set)
        
        Incidencia
            + int Id (get)
            + int IdUsuario (get/set)
            + String Descripcion (get/set)

    Interfaces/
        Repositories/
            Grupo/
                IRepositoryGrupos
                    + getAllGrupos() : Grupo[]
            
            Departamento/
                IRepositoryDepartamento
                    + getAllDepartamentos() : Departamento[]

DATA/
    DataSources/
        GrupoDataSource implements IDataSourceGrupos
            - List<Grupo> _listaGrupos
            + getGrupos() : Grupo[]
        
        DepartamentoDataSource implements IDataSourceDepartamentos
            - List<Departamento> _listaDepartamentos
            + getDepartamentos() : Departamento[]
    
    Repositories/
        RepositoryGrupos implements IRepositoryGrupos
        //Se le inyecta IDataSourceGrupos
            - IDataSourceGrupos _dataSourceGrupos
            + getAllGrupos() : Grupo[]

        RepositoryDepartamentos implements IRepositoryDepartamento
        //Se le inyecta IDataSourceDepartamentos
            - IDataSourceDepartamentos _dataSourceDepartamentos
            + getAllDepartamentos() : Departamento[]
    
    Interfaces/
        IDataSourceGrupos
            + getGrupos() : Grupo[]

        IDataSourceDepartamentos
            + getDepartamentos() : Departamento[]
APPLICATION/
    Dtos/
        ComunicarIncidenciaDTO
            + String TipoUsuario (get/set)
            //Opcionales 
            + List<Grupo>? listaGrupos (get/set)
            + List<Departamento>? listaDepartamentos (get/set)
            + int SectorSeleccionado (get/set)
            //nombre y apellidos son necesarios para los Tag Helpers de los inputs (<input asp-for="Nombre">)
            //El programa buscara la propiedad Nombre dentro del DTO; si no la encuentra, da error
            + String Nombre (get/set)
            + String Apellidos (get/set)
            + String Descripcion (get/set)

        ConfirmacionIncidenciaDTO
            + String TipoUsuario (get)
            + String NombreCompleto (get)
            + String NombreSector (get)
            + String Descripcion (get)

    Interfaces/
        IUseCaseConfirmarIncidencia
            + execute(ComunicarIncidenciaDTO dto) : ConfirmarIncidenciaDTO
        
        IUseCaseGetComunicarIncidenciaDTO
            + execute(ComunicarIncidenciaDTO? dto) : ComunicarIncidenciaDTO

    UseCases/
        UseCaseConfirmarIncidencia implements IUseCaseConfirmarIncidencia
        //Se le inyecta IRepositoryGrupos, IRepositoryDepartamentos
            - IRepositoryGrupos _repositoryGrupos
            - IRepositoryDepartamentos _repositoryDepartamentos
            + execute(ComunicarIncidenciaDTO dto) : ConfirmarIncidenciaDTO
            //Mira dto.TipoUsuario y dto.SectorSeleccionadoId para buscar el nombre del grupo/departamento
            //Coge los demas datos del dto
            //Construye y devuelve un ConfirmarIncidenciaDTO con todos los textos listos
        
        UseCaseGetComunicarIncidenciaDTO implements IUseCaseGetComunicarIncidenciaDTO
        //Se le inyecta IRepositoryGrupos, IRepositoryDepartamentos
            - IRepositoryGrupos _repositoryGrupos
            - IRepositoryDepartamentos _repositoryDepartamentos
            + execute(ComunicarIncidenciaDTO? dto) : ComunicarIncidenciaDTO
            //Necesita recibir el DTO para saber el tipoUsuario seleccionado
            //Si dto es null (primera carga), crea uno nuevo vacio
            //Si dto.TipoUsuario == "Alumno", rellena dto.ListaGrupos
            //Si es igual a "Profesor", rellena dto.ListaDepartamentos
            //Devuelve el ComunicarIncidenciaDTO con la lista cargada

PRESENTATION/
    Controllers/
        HomeController
        //Se le inyecta IUseCaseConfirmarIncidencia, IUseCaseGetComunicarIncidenciaDTO
            [HttpGet]
            + IActionResult Index() : View(dto)
            //Llama a UseCaseGetComunicarIncidenciaDTO.execute()

            [HttpPost]
            + IActionResult Index(ComunicarIncidenciaDTO dto) : View(dto)
            //Llama a UseCaseGetComunicarIncidenciaDTO.execute(dto) para cargar el desplegable

            [HttpPost]
            + IActionResult Confirmacion(ComunicarIncidenciaDTO dto) : View(confirmacionDTO)
            //Llama a UseCaseConfirmarIncidencia.execute(dto) para obtener ConfirmarIncidenciaDTO

    Views/
        Index.cshtml
        Confirmacion.cshtml