using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public enum Pattern
    {
        None = 0,
        Line,
        InnerWalls,
        Style1,
        Style2,
        Style3,
        Style4,
        Style5,
        Empty0,
        Empty1,
        Empty2,
        Empty3,
        Empty4,
        None0,
        None1,
        None2,
        None3,
        None4,
        None5,
        __LAST__
    }

    public GameObject PREFABBlock;
    public GameObject PREFABWall;
    public GameObject PREFABOrb;

    private void Start()
    {
        for (int i = 0; i < 1800; ++i)
        {
            GenerateLine(i);
        }
    }

    private void GenerateLine(int y)
    {
        Pattern pattern = (Pattern)Random.Range(0, (int)Pattern.__LAST__);

        switch (pattern)
        {
            case Pattern.Line:
                Instantiate(PREFABBlock, new Vector3(-2, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABBlock, new Vector3(-1, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABBlock, new Vector3(0, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABBlock, new Vector3(1, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABBlock, new Vector3(2, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.InnerWalls:
                Instantiate(PREFABWall, new Vector3(-1.5f, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABWall, new Vector3(1.5f, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Style1:
                Instantiate(PREFABBlock, new Vector3(-2, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABWall, new Vector3(-1.5f, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Style2:
                Instantiate(PREFABBlock, new Vector3(2, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABWall, new Vector3(1.5f, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Style3:
                Instantiate(PREFABWall, new Vector3(-1.5f, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABWall, new Vector3(-.5f, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Style4:
                Instantiate(PREFABBlock, new Vector3(-1, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Style5:
                Instantiate(PREFABBlock, new Vector3(1, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABWall, new Vector3(.5f, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Empty0:
                Instantiate(PREFABOrb, new Vector3(0, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Empty1:
                Instantiate(PREFABOrb, new Vector3(-1, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABOrb, new Vector3(1, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Empty2:
                Instantiate(PREFABOrb, new Vector3(-2, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Empty3:
                Instantiate(PREFABOrb, new Vector3(1, y + 5, 0), Quaternion.identity, transform);
                break;

            case Pattern.Empty4:
                Instantiate(PREFABOrb, new Vector3(-2, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABOrb, new Vector3(0, y + 5, 0), Quaternion.identity, transform);
                Instantiate(PREFABOrb, new Vector3(2, y + 5, 0), Quaternion.identity, transform);
                break;

            default: break;
        }
    }

}
