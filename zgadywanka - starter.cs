/****************************************************************************** 
WDP C#, Zgadywanka
*******************************************************************************/
using System;
using System.Collections.Generic;
using System.Threading;

class HelloWorld {
  static void Main() {
        List<string> rysunkiWisielca = UtworzRysunkiWisielca();  
        List<string> listaHasel = UtworzListeHasel();            
        string wylosowaneHaslo = WylosujHaslo(listaHasel);
        (string hasloDoWyswietlenia, int liczbaNieLiter) = ZakryjHaslo(wylosowaneHaslo);
        OdgadujHaslo(wylosowaneHaslo, hasloDoWyswietlenia, liczbaNieLiter, rysunkiWisielca);
  }
}