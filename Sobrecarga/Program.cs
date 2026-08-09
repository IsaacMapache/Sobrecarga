namespace sobrecarga
{
    class programa
    {
        static void Main(string[] args)
        {
            matematicas mates = new matematicas();
            Console.WriteLine(mates.sumar(4, 5));

            // Metodo ahora con string

            Console.WriteLine(mates.sumar("4","5"));

            // Metodo con el array

            int[] numeros = new int[]
            {
                1,2,3
            };

            Console.WriteLine(mates.sumar(numeros));
        }
    }

    class matematicas
    {

        public int sumar(int a, int b)
        {
            return a + b;
        }

        //Aqui la diferencia es lo que recibimos pero no lo que regresamos
        public int sumar(string a, string b)
        {
            return int.Parse(a) + int.Parse(b);
        } 

        public int sumar(int[] numeros)
        {
            int resultado = 0;
            int i = 0;

            while(i < numeros.Length)
            {
                resultado += numeros[i]; 
                i++;
            }

            return resultado;
        }
    }
}