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
            - GrupoDatSource _dataSourceGrupos
            + getAllGrupos() : Grupo[]

        RepositoryDepartamentos implements IRepositoryDepartamento
        //Se le inyecta IDataSourceDepartamentos
            - DepartamentoDataSource _dataSourceDepartamentos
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
        IUseCaseBuscarNombreSector
            + execute(int idSector = 0) : ConfirmarIncidenciaDTO
        
        IUseCaseGetComunicarIncidenciaDTO
            + execute() : ComunicarIncidenciaDTO

    UseCases/
        UseCaseBuscarNombreSector implements IUseCaseBuscarNombreSector
        //Se le inyecta IRepositoryGrupos, IRepositoryDepartamentos
            - RepositoryGrupos _repositoryGrupos
            - RepositoryDepartamentos _repositoryDepartamentos
            + execute(int idSector = 0) : ConfirmarIncidenciaDTO
        
        UseCaseGetComunicarIncidenciaDTO implements IUseCaseGetComunicarIncidenciaDTO
        //Se le inyecta IRepositoryGrupos, IRepositoryDepartamentos
            - RepositoryGrupos _repositoryGrupos
            - RepositoryDepartamentos _repositoryDepartamentos
            + execute() : ComunicarIncidenciaDTO
            //Rellena listaGrupos/listaDepartamentos segun el tipoUsuario seleccionado

PRESENTATION/
    Controllers/
        HomeController
        //Se le inyecta 
    Views/