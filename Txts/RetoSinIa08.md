```java

DOMAIN/
    Entities/
        Usuario
            + int Id (get)
            + String Nombre (get/set)
            + String Apellido (get/set)
        
        //Hereda de Usuario
        Profesor 
            + int idDepartamento (get/set)
        
        //Hereda de Usuario
        Alumno
            + int idGrupo (get/set)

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
                IRepositoryGetGrupos
                    + execute() : Grupo[]
            
            Departamento/
                IRepositoryGetDepartamento
                    + execute() : Departamento[]
            
            Usuario/
                IRepositoryIsUsuario
                    + execute() : boolean

DATA/
    DataSources/
        GrupoDataSource
            - List<Grupo> _listaGrupos
            + getGrupos() : Grupo[]
        
        DepartamentoDataSource
            - List<Departamento> _listaDepartamentos
            + getDepartamentos() : Departamento[]
        
        UsuarioDataSource
            - List<Usuario> _listaUsuarios
            + getUsuarios(): Usuario[]
APPLICATION/
PRESENTATION/