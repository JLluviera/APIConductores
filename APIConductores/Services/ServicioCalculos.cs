namespace APIConductores.Services
{
    public class ServicioCalculos
    {
        private static int VelMax (string zona)
        {
            zona = zona.Trim();
            zona = zona.ToLower();

            switch (zona)
            {
                case "ciudad" :
                    return 45;
                case "escuela":
                    return 30;
                case "ruta":
                    return 90;
                case "camino de tierra":
                    return 60;
                case "":
                    return -1;
                default:
                    return 60;
            }
        }
        public static int CalcularPuntos(int velocidad, string zona)
        {
            int velMax = VelMax (zona);

            if (velMax == -1)
            {
                return -1;
            }

            if (velocidad <= velMax)
            {
                return 10;
            }
            else
            { return 0; }
        }
    }
}
