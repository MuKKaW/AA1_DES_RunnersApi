namespace Models;

public abstract class Recorridos{
    public int Id {get;set;}
    public double Kilometros {get;set;} = 0.0;
    public int Calorias {get;set;} = 0;
    public string Nombre {get;set;} = "";
    public DateTime Fecha {get;set;} = DateTime.Now;
    public string Comentario {get;set;} = "";


    public Recorridos(){}

    public Recorridos (double kilometros, int calorias, string nombre, string comentario, DateTime fecha ){
        Kilometros = kilometros;
        Calorias = calorias;
        Nombre = nombre;
        Comentario = comentario;
        Fecha = fecha;
    }

}