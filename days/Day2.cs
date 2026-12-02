namespace AdventOfCode2026 {
    public class Day2 : Day<int> {
        const char INITIAL_POSITION = 'r';
        const string ORDER = "roygbv";
        Dictionary<char, int> positions = new Dictionary<char, int>{
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5}
        };
        private string program;
        public Day2() {
            program = ReadFile();
        }
        private string ReadFile() {
            return File.ReadAllText("inputs/day2.txt").Trim();
        }
        public override int Part1() {
            char curr = INITIAL_POSITION;
            int total = 0;
            for (int i = 0; i < program.Length; i++) {
                if (positions[curr] >= positions[program[i]]) {
                    // account for 'looping' the waypoints
                    total += positions.Count - positions[curr] + positions[program[i]];
                } else {
                    // simple subtraction to find the difference in positions
                    total += positions[program[i]] - positions[curr];
                }
                curr = program[i];
            }
            return total;
        }
        public override int Part2() {
            char curr = INITIAL_POSITION;
            
            // count how many of each waypoint exists
            Dictionary<char, int> counts = new Dictionary<char, int>();
            for (int i = 0; i < program.Length; i++) {
                if (!counts.ContainsKey(program[i])) counts[program[i]] = 0;
                counts[program[i]]++;
            }

            // sum it assuming it goes through the waypoints furthest apart every time
            bool[] visited = new bool[positions.Count];
            int total = 0;
            for (int i = 0; i < counts.Count; i++) {
                // get the largest unvisited position
                char next = curr;
                while (visited[positions[next]] || !counts.ContainsKey(next)) {
                    int pos = positions[next] - 1;
                    if (pos < 0) pos = positions.Count - 1;
                    next = ORDER[pos];
                }
                visited[positions[next]] = true;

                // calculate the new total
                total += (counts[next] - 1) * positions.Count;
                if (positions[curr] >= positions[next]) {
                    // account for 'looping' the waypoints
                    total += positions.Count - positions[curr] + positions[next];
                } else {
                    // simple subtraction to find the difference in positions
                    total += positions[next] - positions[curr];
                }

                // simulate moving across a lot of the current waypoint
                curr = next;
            }
            return total;
        }
    }
}