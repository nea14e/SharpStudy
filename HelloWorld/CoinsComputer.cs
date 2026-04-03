namespace HelloWorld;

public static class CoinsComputer
{
    public static int[][] GetCombinations(int[] coinValues, int sum, int[]? currentCombination = null)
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
        int[][] result = [];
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
                    return [newCombination];
                }
            }
            else
            {
                var oneResult = GetCombinations(coinValues, sum, newCombination);
                result = result.Concat(oneResult)
                    .ToArray();
            }

            coinCount++;
        } while (newSum < sum);
        
        return result;
    }
}