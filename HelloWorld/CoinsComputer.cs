namespace HelloWorld;

public static class CoinsComputer
{
    public static void GetCombinations(int[] coinValues, int sum, int[]? currentCombination = null)
    {
        currentCombination ??= [];

        var previousCoinSum = 0;
        for (int i = 0; i < currentCombination.Length; i++)
        {
            previousCoinSum += coinValues[i] * currentCombination[i];
        }
        
        var coinValue = coinValues[currentCombination.Length];
        var coinCount = 0;
        int newSum;
        do
        {
            newSum = coinValue * coinCount + previousCoinSum;
            
            var newCombination = new int[currentCombination.Length + 1];
            Array.Copy(currentCombination, newCombination, currentCombination.Length);
            newCombination[currentCombination.Length] = coinCount;

            if (newCombination.Length == coinValues.Length)
            {
                if (newSum == sum)
                {
                    Console.WriteLine("CoinsComputer: result: " + string.Join(", ", newCombination));
                    return;
                }
            }
            else
            {
                GetCombinations(coinValues, sum, newCombination);
            }

            coinCount++;
        } while (newSum < sum);
    }
}