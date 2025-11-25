namespace Models;

public abstract class Runners{
    public int Id {get;set;}
    public string Nombre {get;set;} = "";
    public string Apellido {get;set;} = "";
    public string DNI {get;set;} = "";
    public string Correo {get;set;} = "";
    public string Contraseña {get;set;} = "";
    public bool Valido {get;set;} = true;


    public Runners(){}

    public Runners (string nombre, string apellido, string dni, string correo, string contraseña, bool valido ){
        Nombre = nombre;
        Apellido = apellido;
        DNI = dni;
        Correo = correo;
        Contraseña = contraseña;
        Valido = valido;
    }

}
