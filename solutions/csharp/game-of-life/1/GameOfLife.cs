using System;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int h = matrix.GetLength(0);
        int w = matrix.GetLength(1);

        var Scores = new int[h,w];
        var NextGen = new int[h,w];

        for (int i = 0; i < h; i++) {
            for (int k = 0; k < w; k++) {
                if (matrix[i,k] == 1) {
                    try { Scores[i-1,k-1]++; } catch (Exception) {}
                    try { Scores[i-1,k]++; } catch (Exception) {}
                    try { Scores[i-1,k+1]++; } catch (Exception) {}
                    try { Scores[i,k-1]++; } catch (Exception) {}
                    try { Scores[i,k+1]++; } catch (Exception) {}
                    try { Scores[i+1,k-1]++; } catch (Exception) {}
                    try { Scores[i+1,k]++; } catch (Exception) {}
                    try { Scores[i+1,k+1]++; } catch (Exception) {}
                }
            }
        }
        
        for (int i = 0; i < h; i++) {
            for (int k = 0; k < w; k++) {
                if (Scores[i,k] == 2 && matrix[i,k] == 1) NextGen[i,k] = 1;
                if (Scores[i,k] == 3) NextGen[i,k] = 1;
            }
        }

        return NextGen;
    }
}
