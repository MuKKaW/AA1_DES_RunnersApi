namespace Models;

public abstract class Grupos{
    public int Id {get;set;}
    public string Nombre {get;set;} = "";
    public string Region {get;set;} = "";
    public int Puntos {get;set;} = 0;
    public int Nivel {get;set;} = 0;
    public DateTime Fecha {get;set;} = DateTime.Now;


    public Grupos(){}

    public Grupos (string nombre, string region, int puntos, int nivel, DateTime fecha ){
        Nombre = nombre;
        Region = region;
        Puntos = puntos;
        Nivel = nivel;
        Fecha = fecha;
    }

}