using UnityEngine;

namespace GameJamITB.Coffee
{
    /// <summary>Barang yang bisa dibawa barista.</summary>
    public enum CoffeeItem
    {
        None,
        GroundPortafilter,  // portafilter berisi bubuk kopi (dari grinder)
        TampedPortafilter,  // sudah dipadatkan (dari tamper)
        Espresso,           // dari mesin espresso
        Americano,          // espresso + air panas (dari ketel)
    }

    public static class CoffeeItemInfo
    {
        public static string Label(CoffeeItem item) => item switch
        {
            CoffeeItem.GroundPortafilter => "Portafilter (bubuk)",
            CoffeeItem.TampedPortafilter => "Portafilter (dipadatkan)",
            CoffeeItem.Espresso => "Espresso",
            CoffeeItem.Americano => "Americano",
            _ => "-",
        };

        public static Color Color(CoffeeItem item) => item switch
        {
            CoffeeItem.GroundPortafilter => new Color(0.45f, 0.3f, 0.18f),
            CoffeeItem.TampedPortafilter => new Color(0.3f, 0.18f, 0.1f),
            CoffeeItem.Espresso => new Color(0.2f, 0.1f, 0.05f),
            CoffeeItem.Americano => new Color(0.35f, 0.2f, 0.1f),
            _ => UnityEngine.Color.clear,
        };

        public static bool IsDrink(CoffeeItem item) => item == CoffeeItem.Espresso || item == CoffeeItem.Americano;
    }
}
