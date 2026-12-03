using System;
using UnityEngine;

namespace SqueakyLane.EditorTools
{
    // 036: độ nhô của lưới mắt so với mặt kính, đo cho từng đỉnh rồi làm mượt. Ép thẳng từng đỉnh vào vỏ xe thì
    // đỉnh bắn trượt treo lơ lửng cạnh đỉnh bám sâu, xe nằm ngang lộ mép mắt răng cưa.
    internal static class EyeRelief
    {
        // Tia bắn từ ngoài vào, xuất phát cách mặt kính Reach; nhận vỏ nhô tối đa Outward, lõm tối đa Inward.
        private const float Reach = .25f, Outward = .07f, Inward = .16f;
        // Chỗ vỏ còn cao hơn mặt đã mượt quá Margin thì nâng mặt lên, mỗi lần tối đa MaxRaise.
        private const float Margin = .008f, MaxRaise = .05f;
        private const int SmoothPasses = 3, RaisePasses = 2, RaiseRounds = 2;
        // Lệch nhẹ theo bề ngang khi tia lọt đúng đường ghép giữa hai tam giác.
        private static readonly float[] Jitters = { 0, .0011f, -.0013f };

        // flats[hàng, cột] là đỉnh lưới trên mặt phẳng kính; covered đánh dấu đỉnh nằm trong phần mắt nhìn thấy.
        public static float[,] Offsets(Vector3[] points, int[] faces, Vector3[,] flats, bool[,] covered, Vector3 normal)
        {
            int rows = flats.GetLength(0), columns = flats.GetLength(1);
            var hits = new float[rows, columns];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++) { hits[r, c] = Probe(points, faces, flats[r, c], normal); }
            }

            // Trung vị bỏ gai lẻ trước, làm mượt, rồi mới nâng chỗ mắt bị chìm dưới vỏ.
            var surface = Blur(Median(Filled(hits)), SmoothPasses);
            for (int round = 0; round < RaiseRounds; round++)
            {
                var need = new float[rows, columns];
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        if (covered[r, c] && !float.IsNaN(hits[r, c]))
                        {
                            need[r, c] = Mathf.Clamp(hits[r, c] - surface[r, c] - Margin, 0, MaxRaise);
                        }
                    }
                }

                var raise = Blur(Around(need, Largest), RaisePasses);
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++) { surface[r, c] += raise[r, c]; }
                }
            }

            return surface;
        }

        // Khoảng cách từ mặt kính tới vỏ xe theo pháp tuyến (dương là nhô ra); NaN khi tia không trúng.
        private static float Probe(Vector3[] points, int[] faces, Vector3 flat, Vector3 normal)
        {
            var direction = -normal;
            foreach (float jitter in Jitters)
            {
                var origin = flat + new Vector3(0, 0, jitter) + normal * Reach;
                float nearest = Reach + Inward;
                bool hit = false;
                for (int i = 0; i < faces.Length; i += 3)
                {
                    var a = points[faces[i]];
                    var edge1 = points[faces[i + 1]] - a;
                    var edge2 = points[faces[i + 2]] - a;
                    var p = Vector3.Cross(direction, edge2);
                    float determinant = Vector3.Dot(edge1, p);
                    if (determinant > -1e-8f && determinant < 1e-8f) { continue; }
                    var s = origin - a;
                    float u = Vector3.Dot(s, p) / determinant;
                    if (u < 0 || u > 1) { continue; }
                    var q = Vector3.Cross(s, edge1);
                    float v = Vector3.Dot(direction, q) / determinant;
                    if (v < 0 || u + v > 1) { continue; }
                    float distance = Vector3.Dot(edge2, q) / determinant;
                    if (distance > Reach - Outward && distance < nearest)
                    {
                        nearest = distance;
                        hit = true;
                    }
                }

                if (hit) { return Reach - nearest; }
            }

            return float.NaN;
        }

        // Lấp đỉnh trượt bằng trung bình các đỉnh kề, lan dần từ mép vùng đã trúng.
        private static float[,] Filled(float[,] source)
        {
            var current = (float[,])source.Clone();
            bool grew = true;
            while (grew)
            {
                grew = false;
                var next = (float[,])current.Clone();
                for (int r = 0; r < current.GetLength(0); r++)
                {
                    for (int c = 0; c < current.GetLength(1); c++)
                    {
                        if (!float.IsNaN(current[r, c])) { continue; }
                        float sum = 0;
                        int count = 0;
                        for (int y = Mathf.Max(0, r - 1); y <= Mathf.Min(current.GetLength(0) - 1, r + 1); y++)
                        {
                            for (int x = Mathf.Max(0, c - 1); x <= Mathf.Min(current.GetLength(1) - 1, c + 1); x++)
                            {
                                if (float.IsNaN(current[y, x])) { continue; }
                                sum += current[y, x];
                                count++;
                            }
                        }

                        if (count == 0) { continue; }
                        next[r, c] = sum / count;
                        grew = true;
                    }
                }

                current = next;
            }

            // Không đỉnh nào trúng vỏ: giữ mắt phẳng trên kính.
            for (int r = 0; r < current.GetLength(0); r++)
            {
                for (int c = 0; c < current.GetLength(1); c++)
                {
                    if (float.IsNaN(current[r, c])) { current[r, c] = 0; }
                }
            }

            return current;
        }

        private static float[,] Median(float[,] source) => Around(source, values =>
        {
            Array.Sort(values);
            return values[values.Length / 2];
        });

        private static float Largest(float[] values) => Mathf.Max(values);

        private static float[,] Around(float[,] source, Func<float[], float> pick)
        {
            var result = new float[source.GetLength(0), source.GetLength(1)];
            for (int r = 0; r < result.GetLength(0); r++)
            {
                for (int c = 0; c < result.GetLength(1); c++) { result[r, c] = pick(Neighbours(source, r, c)); }
            }

            return result;
        }

        // Ô 3×3 quanh một đỉnh; ở mép lưới thì lặp lại hàng/cột ngoài cùng.
        private static float[] Neighbours(float[,] grid, int row, int column)
        {
            var values = new float[9];
            for (int i = 0; i < 9; i++)
            {
                values[i] = grid[Mathf.Clamp(row + i / 3 - 1, 0, grid.GetLength(0) - 1),
                    Mathf.Clamp(column + i % 3 - 1, 0, grid.GetLength(1) - 1)];
            }

            return values;
        }

        // Mỗi lượt trộn 1-2-1 theo hàng ngang rồi theo cột.
        private static float[,] Blur(float[,] source, int passes)
        {
            int rows = source.GetLength(0), columns = source.GetLength(1);
            var current = source;
            for (int pass = 0; pass < passes; pass++)
            {
                var across = new float[rows, columns];
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        across[r, c] = (current[r, Mathf.Max(0, c - 1)] + 2 * current[r, c]
                            + current[r, Mathf.Min(columns - 1, c + 1)]) * .25f;
                    }
                }

                var down = new float[rows, columns];
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        down[r, c] = (across[Mathf.Max(0, r - 1), c] + 2 * across[r, c]
                            + across[Mathf.Min(rows - 1, r + 1), c]) * .25f;
                    }
                }

                current = down;
            }

            return current;
        }
    }
}
