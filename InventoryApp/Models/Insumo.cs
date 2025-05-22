using SQLite;
using System.ComponentModel;

namespace InventoryApp.Models;

public class Insumo : INotifyPropertyChanged
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Unidad { get; set; } = string.Empty;
    public decimal PrecioTotal { get; set; }
    public double CantidadTotal { get; set; }

    private double cantidadUsada;
    public double CantidadUsada
    {
        get => cantidadUsada;
        set
        {
            if (cantidadUsada != value)
            {
                cantidadUsada = value;
                OnPropertyChanged(nameof(CantidadUsada));
                OnPropertyChanged(nameof(CostoParcial));
            }
        }
    }

    private bool seleccionado;
    public bool Seleccionado
    {
        get => seleccionado;
        set
        {
            if (seleccionado != value)
            {
                seleccionado = value;
                OnPropertyChanged(nameof(Seleccionado));
                OnPropertyChanged(nameof(CostoParcial));
            }
        }
    }

    [Ignore] 
    public decimal CostoParcial => Seleccionado && CantidadTotal > 0 ? (PrecioTotal / (decimal)CantidadTotal) * (decimal)CantidadUsada
        : 0;

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
