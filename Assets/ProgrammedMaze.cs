using UnityEngine;
using System.Collections.Generic;

public class ProgrammedMaze : MonoBehaviour
{
    public static int currentLevel = 1; // Persists across scene reloads

    public int width = 21;           // Base width (automatically scales with level)
    public int height = 21;          // Base height (automatically scales with level)
    public float cellSize = 3f;      // 3 units wide so Player fits cleanly
    public float wallHeight = 3.5f;
    [Range(0f, 0.5f)]
    public float loopChance = 0.25f; // Automatically decreases as level increases

    public Transform player;
    public Transform exitGoal;

    private int[,] grid;

    void Start()
    {
        BuildMaze();
    }

    void BuildMaze()
    {
        // Scale difficulty based on currentLevel
        width = 17 + (currentLevel * 4);   // Level 1 = 21, Level 2 = 25, Level 3 = 29...
        height = 17 + (currentLevel * 4);
        loopChance = Mathf.Max(0.05f, 0.29f - (currentLevel * 0.04f)); // Fewer loops each level

        if (width % 2 == 0) width++;
        if (height % 2 == 0) height++;

        grid = new int[width, height];
        for (int x = 0; x < width; x++)
            for (int z = 0; z < height; z++)
                grid[x, z] = 1; // 1 = Wall, 0 = Path

        // Iterative Recursive Backtracker (carves deep winding paths)
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        Vector2Int start = new Vector2Int(1, 1);
        grid[start.x, start.y] = 0;
        stack.Push(start);

        int[] dx = { 0, 0, 2, -2 };
        int[] dz = { 2, -2, 0, 0 };

        while (stack.Count > 0)
        {
            Vector2Int curr = stack.Peek();
            List<int> dirs = new List<int>();

            for (int d = 0; d < 4; d++)
            {
                int nx = curr.x + dx[d];
                int nz = curr.y + dz[d];
                if (nx > 0 && nx < width - 1 && nz > 0 && nz < height - 1 && grid[nx, nz] == 1)
                    dirs.Add(d);
            }

            if (dirs.Count > 0)
            {
                int dir = dirs[Random.Range(0, dirs.Count)];
                int nx = curr.x + dx[dir];
                int nz = curr.y + dz[dir];

                grid[curr.x + dx[dir] / 2, curr.y + dz[dir] / 2] = 0;
                grid[nx, nz] = 0;
                stack.Push(new Vector2Int(nx, nz));
            }
            else
            {
                stack.Pop();
            }
        }

        // Fixed Loop-Injection: checks actual walls between corridors (x++, z++)
        for (int x = 1; x < width - 1; x++)
        {
            for (int z = 1; z < height - 1; z++)
            {
                if (grid[x, z] == 1 && Random.value < loopChance)
                {
                    if ((grid[x - 1, z] == 0 && grid[x + 1, z] == 0) ||
                        (grid[x, z - 1] == 0 && grid[x, z + 1] == 0))
                    {
                        grid[x, z] = 0;
                    }
                }
            }
        }

        // Fail-safe: guarantee Player start and ExitGoal are always open
        grid[1, 1] = 0;
        grid[1, 2] = 0;
        grid[2, 1] = 0;
        grid[width - 2, height - 2] = 0;
        grid[width - 3, height - 2] = 0;
        grid[width - 2, height - 3] = 0;

        // Spawn 3D wall cubes
        float offsetX = -(width * cellSize) / 2f + (cellSize / 2f);
        float offsetZ = -(height * cellSize) / 2f + (cellSize / 2f);

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (grid[x, z] == 1)
                {
                    GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.name = $"Wall_{x}_{z}";
                    wall.tag = "Wall";
                    wall.transform.parent = this.transform;
                    wall.transform.position = new Vector3(x * cellSize + offsetX, wallHeight / 2f, z * cellSize + offsetZ);
                    wall.transform.localScale = new Vector3(cellSize, wallHeight, cellSize);
                }
            }
        }

        // Auto-place Player at Start and ExitGoal at Opposite Corner
        if (player != null)
            player.position = new Vector3(1 * cellSize + offsetX, 0.5f, 1 * cellSize + offsetZ);

        if (exitGoal != null)
            exitGoal.position = new Vector3((width - 2) * cellSize + offsetX, 0.75f, (height - 2) * cellSize + offsetZ);

        // Auto-adjust Main Camera height so the entire maze fits on screen
        Camera cam = Camera.main;
        if (cam != null)
        {
            float mazeWorldWidth = width * cellSize;
            float mazeWorldHeight = height * cellSize;
            float maxDimension = Mathf.Max(mazeWorldWidth, mazeWorldHeight);

            if (cam.orthographic)
            {
                cam.orthographicSize = (maxDimension / 2f) + cellSize;
                cam.transform.position = new Vector3(0f, 50f, 0f);
            }
            else
            {
                // Perspective camera: calculate exact height from vertical FOV
                float fovRad = cam.fieldOfView * Mathf.Deg2Rad;
                float camHeight = (maxDimension / 2f) / Mathf.Tan(fovRad / 2f) * 1.15f; // 1.15 adds 15% breathing room
                cam.transform.position = new Vector3(0f, camHeight, 0f);
            }

            cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // Look straight down
        }
    }
}