namespace Models;

public abstract class Ventajas{
    public int Id {get;set;}
    public string Nombre {get;set;} = "";
    public string Descripcion {get;set;} = "";

    public Ventajas(){}

    public Ventajas (string nombre, string descripcion ){
        Nombre = nombre;
        Descripcion = descripcion;
    }

}