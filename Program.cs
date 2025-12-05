namespace Counting_Frozen_Segments
{
    class FrozenTunnel
    {
        public static int CountMeltedIce(string tunnel)
        {
            char[] cells = tunnel.ToCharArray();
            int totalMelted = 0;

            while (true)
            {
                bool anyMeltedThisRound = false;

                for (int i = 0; i <= cells.Length - 4; i++)
                {
                    
                    if (cells[i] == '_' && cells[i + 1] == '_' && cells[i + 2] == '_' && cells[i + 3] == 'I')
                    {
                        cells[i + 3] = '_'; 
                        totalMelted++;
                        anyMeltedThisRound = true;
                    }
                }

                if (!anyMeltedThisRound)
                    break; 
            }

            return totalMelted;
        }

        static void Main()
        {
            string example1 = "I___I_I";
            string example2 = "I__I__I";

            Console.WriteLine(CountMeltedIce(example1)); 
            Console.WriteLine(CountMeltedIce(example2)); 
        }
    }
}
