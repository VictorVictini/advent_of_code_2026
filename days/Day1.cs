using Microsoft.VisualBasic;

namespace AdventOfCode2026 {
    public class Day1 : Day<int> {
        private int[] rawIDs;
        private List<int> IDs;
        public Day1() {
            (rawIDs, IDs) = ReadFile();
        }
        private (int[], List<int>) ReadFile() {
            string[] lines = File.ReadAllLines("inputs/day1.txt");            
            int[] tempRawIDs = new int[lines.Length];
            for (int i = 0; i < lines.Length; i++) {
                string line = lines[i];
                tempRawIDs[i] = Convert.ToInt32(line);
            }
            HashSet<int> set = new HashSet<int>(tempRawIDs);
            return (tempRawIDs, new List<int>(set));
        }
        public override int Part1() {
            // use a dictionary to store occurrences
            Dictionary<int, int> count = new Dictionary<int, int>();
            for (int i = 0; i < rawIDs.Length; i++) {
                if (!count.ContainsKey(rawIDs[i])) count[rawIDs[i]] = 0;
                count[rawIDs[i]]++;
            }

            // find 3 most common (i.e. largest counts) from the result
            IDs.Sort((first, second) => {
                return count[second].CompareTo(count[first]);
            });
            return IDs[0] * IDs[1] * IDs[2];
        }
        public override int Part2() {
            return -1;
        }
    }
}