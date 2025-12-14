//*****************************************************************************
//** 2147. Number of Ways to Divide a Long Corridor                 leetcode **
//*****************************************************************************
//** Two seats must sit in harmony, no more, no less in sight,               **
//** Plants may drift between them, ignored by careful might.                **
//** We walk the hall with counted steps, divide when counts align,          **
//** And memoized paths reveal the ways, each corridor by design.            **
//*****************************************************************************

#define MOD 1000000007

static int** dp;
static char* gCorridor;
static int n;

int dfs(int currentIndex, int seatsInSection)
{
    if (currentIndex >= n)
    {
        return (seatsInSection == 2) ? 1 : 0;
    }

    if (dp[currentIndex][seatsInSection] != -1)
    {
        return dp[currentIndex][seatsInSection];
    }

    int newSeatsCount = seatsInSection;

    if (gCorridor[currentIndex] == 'S')
    {
        newSeatsCount++;
    }

    if (newSeatsCount > 2)
    {
        dp[currentIndex][seatsInSection] = 0;
        return 0;
    }

    int retval = dfs(currentIndex + 1, newSeatsCount);

    if (newSeatsCount == 2)
    {
        retval += dfs(currentIndex + 1, 0);
        retval %= MOD;
    }

    dp[currentIndex][seatsInSection] = retval;
    return retval;
}

int numberOfWays(char* corridor) {
    gCorridor = corridor;
    n = (int)strlen(corridor);

    dp = (int**)malloc(n * sizeof(int*));
    for (int i = 0; i < n; i++)
    {
        dp[i] = (int*)malloc(3 * sizeof(int));
        for (int j = 0; j < 3; j++)
        {
            dp[i][j] = -1;
        }
    }

    int retval = dfs(0, 0);

    for (int i = 0; i < n; i++)
    {
        free(dp[i]);
    }
    free(dp);

    return retval;
}