namespace ExamenMvvm.ViewModels;
  
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public partial class CalculadoraViewModel : ObservableObject
{
  [ObservableProperty] 
  private decimal producto1; 

  [ObservableProperty] 
   private decimal producto2; 

   [ObservableProperty]
   private decimal producto3;

   [ObservableProperty]

   private decimal subtotal;

   [ObservableProperty]
   private decimal descuento; 

   [ObservableProperty]
   private decimal total;

[RelayCommand]

private void Calcular()
    {
      Subtotal = Producto1 + Producto2 + Producto3;
      Descuento = CalcularDescuento(Subtotal);
      Total = Subtotal - Descuento;  
} 

[RelayCommand]
private void Limpiar()
    {
       Producto1 = 0; 
       Producto2 = 0;
       Producto3 = 0;
       Subtotal = 0;
       Descuento = 0;
       Total = 0;
    } 

    private decimal CalcularDescuento(decimal subtotal)
    {
        
      if(subtotal >= 1000 && subtotal <= 4999.99m)
      return subtotal * 0.10m;
    else if(subtotal >= 5000 && subtotal <= 9999.99m)
    return subtotal * 0.20m;
    else if(subtotal >= 10000 && subtotal <= 19000.99m)
     return subtotal * 0.30m;
     else 
        return 0;
    }


} 

