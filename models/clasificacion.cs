namespace Models;

public abstract class Clasificacion{
    public int Id {get;set;}
    public string Titulo {get;set;} = "";
    public bool Visible {get;set;} = true;
    public DateTime Fecha {get;set;} = DateTime.Now;

    public Clasificacion(){}

    public Clasificacion (string titulo, bool visible, int puntos, int nivel, DateTime fecha ){
        Titulo = titulo;
        Visible = visible;
        Fecha = fecha;
    }

}