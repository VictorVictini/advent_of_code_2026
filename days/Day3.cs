namespace AdventOfCode2026 {
    public class Day3 : Day<int> {
        const char TREE_CHARACTER = '#';
        private string[] map;
        private List<int>[] cols;
        public Day3() {
            (map, cols) = ReadFile();
        }
        private (string[], List<int>[]) ReadFile() {
            string[] tempMap = File.ReadAllLines("inputs/day3.txt");

            // create a data structure storing all columns' tree coordinates for each row cell
            // ordered traversal order helps with traversal later
            List<int>[] tempCols = new List<int>[tempMap.Length];
            for (int row = 0; row < tempMap.Length; row++) {
                tempCols[row] = new List<int>();
            }
            for (int row = 0; row < tempMap.Length; row++) {
                for (int col = 0; col < tempMap[row].Length; col++) {
                    if (tempMap[row][col] == TREE_CHARACTER) tempCols[row].Add(col);
                }
            }
            return (tempMap, tempCols);
        }
        public override int Part1() {
            // traverse the data structure, using its data about the next coordinates to determine if a square exists
            int count = 0;
            for (int row = 0; row < map.Length; row++) {
                List<int> columns = cols[row];
                for (int col = 0; col < columns.Count; col++) {
                    for (int next = col + 1; next < columns.Count; next++) {
                        // check if other coordinates exist for given columns + rows
                        // use map directly for these checks, since O(1) check instead of data structure O(logn) check (using binary search)
                        int diff = columns[next] - columns[col];
                        if (row + diff < map.Length && map[row + diff][columns[col]] == TREE_CHARACTER && map[row + diff][columns[next]] == TREE_CHARACTER) count++;
                    }
                }
            }
            return count;
        }
        public override int Part2() {
            int count = 0;
            HashSet<(int, int, int, int, int, int, int, int)> visited = new HashSet<(int, int, int, int, int, int, int, int)>();
            for (int row = 0; row < map.Length; row++) {
                for (int rightRow = row; rightRow < map.Length; rightRow++) {
                    List<int> columns = cols[row];
                    List<int> rightColumns = cols[rightRow];

                    // first coord is row, columns[col]
                    for (int topCol = 0; topCol < columns.Count; topCol++) {

                        // second coord is rightRow, rightColumns[rightCol]
                        for (int rightCol = 0; rightCol < rightColumns.Count; rightCol++) {
                            if (row == rightRow && topCol == rightCol) continue; // ignore the same coordinates appearing
                            if (rightColumns[rightCol] < columns[topCol]) continue; // ignore if second coord is not to the right of first, if same then it's an ordinary square

                            // determine if there exists any diagonal or otherwise squares using differences in coordinates
                            int rowDiff = rightRow - row;
                            int colDiff = rightColumns[rightCol] - columns[topCol];

                            // calculate leftmost edge's coordinates
                            int leftCol = columns[topCol] - rowDiff;
                            int leftRow = row + colDiff;
                            if (leftRow < 0 || leftRow >= map.Length) continue;
                            if (leftCol < 0 || leftCol >= map[leftRow].Length) continue;

                            // calculate bottom edge's coordinates
                            int bottomCol = rightColumns[rightCol] - rowDiff;
                            int bottomRow = rightRow + colDiff;
                            if (bottomRow < 0 || bottomRow >= map.Length) continue;
                            if (bottomCol < 0 || bottomCol >= map[bottomCol].Length) continue;

                            // when it is an unrotated square, both the top line and the right lines both trigger the above, so this ensures the same square is not matched more than once
                            int[][] coords = new int[][]{
                                new int[]{row, columns[topCol]},
                                new int[]{rightRow, rightColumns[rightCol]},
                                new int[]{leftRow, leftCol},
                                new int[]{bottomRow, bottomCol}
                            };
                            Array.Sort(coords, (first, second) => first[0] == second[0] ? first[1].CompareTo(second[1]) : first[0].CompareTo(second[0]));
                            (int, int, int, int, int, int, int, int) key = (coords[0][0], coords[0][1], coords[1][0], coords[1][1], coords[2][0], coords[2][1], coords[3][0], coords[3][1]);
                            if (visited.Contains(key)) continue;
                            visited.Add(key);

                            // verifying the calculated coordinates are trees
                            if (map[leftRow][leftCol] == TREE_CHARACTER && map[bottomRow][bottomCol] == TREE_CHARACTER) count++;
                        }
                    }
                }
            }

            return count;
        }
    }
}